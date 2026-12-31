using Framework.Application.Contracts;
using Taxonomy.Domain.Tags;

namespace Taxonomy.Application.Contracts.Repositories;

public interface ITagRepository : IRepositoryBase<Tag>
{
    Task<bool> SlugExistsAsync(string slug, Guid? excludingId = null, CancellationToken cancellationToken = default);
    Task<IReadOnlyCollection<Tag>> GetByIdsAsync(IReadOnlyCollection<Guid> tagIds, CancellationToken cancellationToken = default);
    Task<IReadOnlyCollection<Tag>> GetActiveAsync(CancellationToken cancellationToken = default);
    Task AddAndSaveAsync(Tag tag, CancellationToken cancellationToken = default);
    Task UpdateAndSaveAsync(Tag tag, CancellationToken cancellationToken = default);
}
