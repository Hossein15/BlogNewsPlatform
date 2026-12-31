using Authors.Domain.Authors;
using Framework.Application.Contracts;

namespace Authors.Application.Contracts;

public interface IAuthorsRepository : IRepositoryBase<Author>
{
    Task<bool> SlugExistsAsync(string slug, Guid? excludingId = null, CancellationToken cancellationToken = default);
    Task<IReadOnlyCollection<Author>> GetActiveAsync(CancellationToken cancellationToken = default);
    Task AddAndSaveAsync(Author author, CancellationToken cancellationToken = default);
    Task UpdateAndSaveAsync(Author author, CancellationToken cancellationToken = default);
}
