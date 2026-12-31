using System.Text.RegularExpressions;
using Authors.Application.Contracts;
using Authors.Domain.Authors;
using Framework.Application;
using Framework.Application.Contracts;
using Framework.Domain;

namespace Authors.Application;

public sealed class AuthorsApplicationService(IAuthorsRepository authorsRepository)
    : ApplicationService, IAuthorsApplicationService
{
    public async Task<AuthorDto?> GetAuthorByIdAsync(Guid authorId, CancellationToken cancellationToken = default)
    {
        var author = await authorsRepository.GetByIdAsync(authorId, cancellationToken);
        return author is null ? null : ToDto(author);
    }

    public async Task<IReadOnlyCollection<AuthorDto>> GetActiveAuthorsAsync(CancellationToken cancellationToken = default) =>
        (await authorsRepository.GetActiveAsync(cancellationToken)).Select(ToDto).ToArray();

    public async Task<OperationResult<AuthorDto>> CreateAuthorAsync(CreateAuthorRequest request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        var slug = CreateSlug(request.Slug, request.DisplayName);
        if (await authorsRepository.SlugExistsAsync(slug, cancellationToken: cancellationToken))
            return OperationResult<AuthorDto>.Failure("An author with this slug already exists.");

        try
        {
            var author = Author.Create(request.DisplayName, slug, request.Biography, request.AvatarUrl);
            await authorsRepository.AddAndSaveAsync(author, cancellationToken);
            return OperationResult<AuthorDto>.Success(ToDto(author));
        }
        catch (DomainException exception)
        {
            return OperationResult<AuthorDto>.Failure(exception.Message);
        }
    }

    public async Task<OperationResult<AuthorDto>> UpdateAuthorAsync(Guid authorId, UpdateAuthorRequest request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        var author = await authorsRepository.GetByIdAsync(authorId, cancellationToken);
        if (author is null) return OperationResult<AuthorDto>.Failure("Author was not found.");

        var slug = CreateSlug(request.Slug, request.DisplayName);
        if (await authorsRepository.SlugExistsAsync(slug, authorId, cancellationToken))
            return OperationResult<AuthorDto>.Failure("An author with this slug already exists.");

        try
        {
            author.Update(request.DisplayName, slug, request.Biography, request.AvatarUrl);
            if (request.IsActive) author.Activate(); else author.Deactivate();
            await authorsRepository.UpdateAndSaveAsync(author, cancellationToken);
            return OperationResult<AuthorDto>.Success(ToDto(author));
        }
        catch (DomainException exception)
        {
            return OperationResult<AuthorDto>.Failure(exception.Message);
        }
    }

    private static string CreateSlug(string? slug, string displayName)
    {
        var source = string.IsNullOrWhiteSpace(slug) ? displayName : slug;
        return Regex.Replace(source.Trim().ToLowerInvariant(), @"[^\p{L}\p{Nd}]+", "-").Trim('-');
    }

    private static AuthorDto ToDto(Author author) =>
        new(author.Id, author.DisplayName, author.Slug, author.Biography, author.AvatarUrl, author.IsActive);
}
