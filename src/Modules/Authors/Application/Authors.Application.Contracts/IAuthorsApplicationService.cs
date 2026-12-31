using Framework.Application.Contracts;

namespace Authors.Application.Contracts;

public interface IAuthorsApplicationService : IApplicationService
{
    Task<AuthorDto?> GetAuthorByIdAsync(Guid authorId, CancellationToken cancellationToken = default);
    Task<IReadOnlyCollection<AuthorDto>> GetActiveAuthorsAsync(CancellationToken cancellationToken = default);
    Task<OperationResult<AuthorDto>> CreateAuthorAsync(CreateAuthorRequest request, CancellationToken cancellationToken = default);
    Task<OperationResult<AuthorDto>> UpdateAuthorAsync(Guid authorId, UpdateAuthorRequest request, CancellationToken cancellationToken = default);
}
