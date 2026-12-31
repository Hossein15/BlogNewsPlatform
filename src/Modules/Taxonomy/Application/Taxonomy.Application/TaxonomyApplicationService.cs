using System.Text.RegularExpressions;
using Framework.Application;
using Framework.Application.Contracts;
using Framework.Domain;
using Taxonomy.Application.Contracts;
using Taxonomy.Application.Contracts.Categories;
using Taxonomy.Application.Contracts.Repositories;
using Taxonomy.Application.Contracts.Tags;
using Taxonomy.Domain.Categories;
using Taxonomy.Domain.Tags;

namespace Taxonomy.Application;

public sealed class TaxonomyApplicationService(
    ICategoryRepository categoryRepository,
    ITagRepository tagRepository) : ApplicationService, ITaxonomyApplicationService
{
    public async Task<CategoryDto?> GetCategoryByIdAsync(Guid categoryId, CancellationToken cancellationToken = default)
    {
        var category = await categoryRepository.GetByIdAsync(categoryId, cancellationToken);
        return category is null ? null : ToDto(category);
    }

    public async Task<IReadOnlyCollection<CategoryDto>> GetActiveCategoriesAsync(CancellationToken cancellationToken = default) =>
        (await categoryRepository.GetActiveAsync(cancellationToken)).Select(ToDto).ToArray();

    public async Task<OperationResult<CategoryDto>> CreateCategoryAsync(CreateCategoryRequest request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        var slug = CreateSlug(request.Slug, request.Name);
        if (await categoryRepository.SlugExistsAsync(slug, cancellationToken: cancellationToken))
            return OperationResult<CategoryDto>.Failure("A category with this slug already exists.");

        if (request.ParentCategoryId is Guid parentId)
        {
            var parent = await categoryRepository.GetByIdAsync(parentId, cancellationToken);
            if (parent is null || !parent.IsActive)
                return OperationResult<CategoryDto>.Failure("The parent category does not exist or is inactive.");
        }

        try
        {
            var category = Category.Create(request.Name, slug, request.Description, request.ParentCategoryId);
            await categoryRepository.AddAndSaveAsync(category, cancellationToken);
            return OperationResult<CategoryDto>.Success(ToDto(category));
        }
        catch (DomainException exception)
        {
            return OperationResult<CategoryDto>.Failure(exception.Message);
        }
    }

    public async Task<OperationResult<CategoryDto>> UpdateCategoryAsync(Guid categoryId, UpdateCategoryRequest request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        var category = await categoryRepository.GetByIdAsync(categoryId, cancellationToken);
        if (category is null) return OperationResult<CategoryDto>.Failure("Category was not found.");

        var slug = CreateSlug(request.Slug, request.Name);
        if (await categoryRepository.SlugExistsAsync(slug, categoryId, cancellationToken))
            return OperationResult<CategoryDto>.Failure("A category with this slug already exists.");

        if (request.ParentCategoryId is Guid parentId)
        {
            var parent = await categoryRepository.GetByIdAsync(parentId, cancellationToken);
            if (parent is null || !parent.IsActive || parent.Id == categoryId)
                return OperationResult<CategoryDto>.Failure("The selected parent category is invalid.");
        }

        try
        {
            category.Update(request.Name, slug, request.Description, request.ParentCategoryId);
            if (request.IsActive) category.Activate(); else category.Deactivate();
            await categoryRepository.UpdateAndSaveAsync(category, cancellationToken);
            return OperationResult<CategoryDto>.Success(ToDto(category));
        }
        catch (DomainException exception)
        {
            return OperationResult<CategoryDto>.Failure(exception.Message);
        }
    }

    public async Task<IReadOnlyCollection<TagDto>> GetTagsByIdsAsync(IReadOnlyCollection<Guid> tagIds, CancellationToken cancellationToken = default)
    {
        if (tagIds.Count == 0) return [];
        return (await tagRepository.GetByIdsAsync(tagIds.Distinct().ToArray(), cancellationToken))
            .Where(tag => tag.IsActive).Select(ToDto).ToArray();
    }

    public async Task<IReadOnlyCollection<TagDto>> GetActiveTagsAsync(CancellationToken cancellationToken = default) =>
        (await tagRepository.GetActiveAsync(cancellationToken)).Select(ToDto).ToArray();

    public async Task<OperationResult<TagDto>> CreateTagAsync(CreateTagRequest request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        var slug = CreateSlug(request.Slug, request.Name);
        if (await tagRepository.SlugExistsAsync(slug, cancellationToken: cancellationToken))
            return OperationResult<TagDto>.Failure("A tag with this slug already exists.");

        try
        {
            var tag = Tag.Create(request.Name, slug);
            await tagRepository.AddAndSaveAsync(tag, cancellationToken);
            return OperationResult<TagDto>.Success(ToDto(tag));
        }
        catch (DomainException exception)
        {
            return OperationResult<TagDto>.Failure(exception.Message);
        }
    }

    public async Task<OperationResult<TagDto>> UpdateTagAsync(Guid tagId, UpdateTagRequest request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        var tag = await tagRepository.GetByIdAsync(tagId, cancellationToken);
        if (tag is null) return OperationResult<TagDto>.Failure("Tag was not found.");

        var slug = CreateSlug(request.Slug, request.Name);
        if (await tagRepository.SlugExistsAsync(slug, tagId, cancellationToken))
            return OperationResult<TagDto>.Failure("A tag with this slug already exists.");

        try
        {
            tag.Update(request.Name, slug);
            if (request.IsActive) tag.Activate(); else tag.Deactivate();
            await tagRepository.UpdateAndSaveAsync(tag, cancellationToken);
            return OperationResult<TagDto>.Success(ToDto(tag));
        }
        catch (DomainException exception)
        {
            return OperationResult<TagDto>.Failure(exception.Message);
        }
    }

    private static string CreateSlug(string? slug, string name)
    {
        var source = string.IsNullOrWhiteSpace(slug) ? name : slug;
        return Regex.Replace(source.Trim().ToLowerInvariant(), @"[^\p{L}\p{Nd}]+", "-").Trim('-');
    }

    private static CategoryDto ToDto(Category category) =>
        new(category.Id, category.Name, category.Slug, category.Description, category.ParentCategoryId, category.IsActive);

    private static TagDto ToDto(Tag tag) => new(tag.Id, tag.Name, tag.Slug, tag.IsActive);
}
