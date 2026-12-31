using System.Text.RegularExpressions;
using Authors.Application.Contracts;
using Framework.Application;
using Framework.Application.Contracts;
using Framework.Domain;
using News.Application.Contracts;
using News.Application.Contracts.Articles;
using News.Application.Contracts.Repositories;
using News.Domain.Articles;
using Taxonomy.Application.Contracts;

namespace News.Application;

public sealed class NewsApplicationService(
    INewsRepository newsRepository,
    IAuthorsApplicationService authorsApplicationService,
    ITaxonomyApplicationService taxonomyApplicationService)
    : ApplicationService, INewsApplicationService
{
    public async Task<NewsDto?> GetByIdAsync(Guid articleId, CancellationToken cancellationToken = default)
    {
        var article = await newsRepository.GetByIdWithTagsAsync(articleId, cancellationToken);
        return article is null || article.IsDeleted ? null : ToDto(article);
    }

    public async Task<NewsDto?> GetPublishedBySlugAsync(string slug, CancellationToken cancellationToken = default)
    {
        var article = await newsRepository.GetBySlugAsync(slug, cancellationToken: cancellationToken);
        return article is null ? null : ToDto(article);
    }

    public async Task<PagedResult<NewsDto>> GetPagedAsync(
        NewsListQuery query,
        bool includeUnpublished = false,
        CancellationToken cancellationToken = default)
    {
        var result = await newsRepository.GetPagedAsync(query, includeUnpublished, cancellationToken);
        return new PagedResult<NewsDto>(
            result.Items.Select(ToDto).ToArray(),
            result.PageNumber,
            result.PageSize,
            result.TotalCount);
    }

    public async Task<OperationResult<NewsDto>> CreateAsync(CreateNewsRequest request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        var referencesValid = await ValidateReferencesAsync(request.AuthorId, request.CategoryId, request.TagIds, cancellationToken);
        if (!referencesValid.Succeeded)
            return OperationResult<NewsDto>.Failure(referencesValid.Errors.ToArray());

        var slug = CreateSlug(request.Slug, request.Title);
        if (await newsRepository.SlugExistsAsync(slug, cancellationToken: cancellationToken))
            return OperationResult<NewsDto>.Failure("An article with this slug already exists.");

        try
        {
            var article = NewsArticle.Create(
                request.Title, slug, request.Summary, request.Body,
                request.AuthorId, request.CategoryId, request.TagIds,
                request.FeaturedImagePath, request.MetaTitle, request.MetaDescription);

            await newsRepository.AddAndSaveAsync(article, cancellationToken);
            return OperationResult<NewsDto>.Success(ToDto(article));
        }
        catch (DomainException exception)
        {
            return OperationResult<NewsDto>.Failure(exception.Message);
        }
    }

    public async Task<OperationResult<NewsDto>> UpdateAsync(Guid articleId, UpdateNewsRequest request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        var article = await newsRepository.GetByIdWithTagsAsync(articleId, cancellationToken);
        if (article is null || article.IsDeleted)
            return OperationResult<NewsDto>.Failure("Article was not found.");

        var referencesValid = await ValidateReferencesAsync(request.AuthorId, request.CategoryId, request.TagIds, cancellationToken);
        if (!referencesValid.Succeeded)
            return OperationResult<NewsDto>.Failure(referencesValid.Errors.ToArray());

        var slug = CreateSlug(request.Slug, request.Title);
        if (await newsRepository.SlugExistsAsync(slug, articleId, cancellationToken))
            return OperationResult<NewsDto>.Failure("An article with this slug already exists.");

        try
        {
            article.Update(
                request.Title, slug, request.Summary, request.Body,
                request.AuthorId, request.CategoryId, request.TagIds,
                request.FeaturedImagePath, request.MetaTitle, request.MetaDescription);

            await newsRepository.UpdateAndSaveAsync(article, cancellationToken);
            return OperationResult<NewsDto>.Success(ToDto(article));
        }
        catch (DomainException exception)
        {
            return OperationResult<NewsDto>.Failure(exception.Message);
        }
    }

    public Task<OperationResult> PublishAsync(Guid articleId, CancellationToken cancellationToken = default) =>
        ChangeStatusAsync(articleId, article => article.Publish(), cancellationToken);

    public Task<OperationResult> ScheduleAsync(Guid articleId, DateTimeOffset scheduledForUtc, CancellationToken cancellationToken = default) =>
        ChangeStatusAsync(articleId, article => article.Schedule(scheduledForUtc), cancellationToken);

    public Task<OperationResult> ArchiveAsync(Guid articleId, CancellationToken cancellationToken = default) =>
        ChangeStatusAsync(articleId, article => article.Archive(), cancellationToken);

    public Task<OperationResult> DeleteAsync(Guid articleId, CancellationToken cancellationToken = default) =>
        ChangeStatusAsync(articleId, article => article.SoftDelete(), cancellationToken);

    public async Task<int> PublishScheduledAsync(CancellationToken cancellationToken = default)
    {
        var utcNow = DateTimeOffset.UtcNow;
        var dueArticles = await newsRepository.GetDueForPublishingAsync(utcNow, cancellationToken);

        foreach (var article in dueArticles)
        {
            article.Publish(utcNow);
            await newsRepository.UpdateAndSaveAsync(article, cancellationToken);
        }

        return dueArticles.Count;
    }

    private async Task<OperationResult> ChangeStatusAsync(
        Guid articleId,
        Action<NewsArticle> change,
        CancellationToken cancellationToken)
    {
        var article = await newsRepository.GetByIdWithTagsAsync(articleId, cancellationToken);
        if (article is null || article.IsDeleted)
            return OperationResult.Failure("Article was not found.");

        try
        {
            change(article);
            await newsRepository.UpdateAndSaveAsync(article, cancellationToken);
            return OperationResult.Success();
        }
        catch (DomainException exception)
        {
            return OperationResult.Failure(exception.Message);
        }
    }

    private async Task<OperationResult> ValidateReferencesAsync(
        Guid authorId,
        Guid categoryId,
        IReadOnlyCollection<Guid>? tagIds,
        CancellationToken cancellationToken)
    {
        var author = await authorsApplicationService.GetAuthorByIdAsync(authorId, cancellationToken);
        if (author is null || !author.IsActive)
            return OperationResult.Failure("The selected author does not exist or is inactive.");

        var category = await taxonomyApplicationService.GetCategoryByIdAsync(categoryId, cancellationToken);
        if (category is null || !category.IsActive)
            return OperationResult.Failure("The selected category does not exist or is inactive.");

        var requestedTags = (tagIds ?? []).Where(id => id != Guid.Empty).Distinct().ToArray();
        var validTags = await taxonomyApplicationService.GetTagsByIdsAsync(requestedTags, cancellationToken);
        if (validTags.Count != requestedTags.Length)
            return OperationResult.Failure("One or more selected tags do not exist or are inactive.");

        return OperationResult.Success();
    }

    private static string CreateSlug(string? slug, string title)
    {
        var source = string.IsNullOrWhiteSpace(slug) ? title : slug;
        return Regex.Replace(source.Trim().ToLowerInvariant(), @"[^\p{L}\p{Nd}]+", "-").Trim('-');
    }

    private static NewsDto ToDto(NewsArticle article) =>
        new(
            article.Id,
            article.Title,
            article.Slug,
            article.Summary,
            article.Body,
            article.AuthorId,
            article.CategoryId,
            article.Tags.Select(tag => tag.TagId).ToArray(),
            article.FeaturedImagePath,
            article.MetaTitle,
            article.MetaDescription,
            article.Status,
            article.ScheduledForUtc,
            article.PublishedOnUtc,
            article.CreatedOnUtc);
}
