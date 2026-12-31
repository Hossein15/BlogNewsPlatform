using Microsoft.EntityFrameworkCore;
using Taxonomy.Application.Contracts.Repositories;
using Taxonomy.Domain.Tags;

namespace Taxonomy.Infrastructure.Persistence.Repositories;

public sealed class TagRepository(TaxonomyDbContext dbContext)
    : Framework.Infrastructure.RepositoryBase<Tag>(dbContext), ITagRepository
{
    public Task<bool> SlugExistsAsync(string slug, Guid? excludingId = null, CancellationToken cancellationToken = default) =>
        dbContext.Set<Tag>().AnyAsync(tag =>
            tag.Slug == slug && (!excludingId.HasValue || tag.Id != excludingId.Value), cancellationToken);

    public async Task<IReadOnlyCollection<Tag>> GetByIdsAsync(IReadOnlyCollection<Guid> tagIds, CancellationToken cancellationToken = default) =>
        await dbContext.Set<Tag>().AsNoTracking()
            .Where(tag => tagIds.Contains(tag.Id))
            .ToArrayAsync(cancellationToken);

    public async Task<IReadOnlyCollection<Tag>> GetActiveAsync(CancellationToken cancellationToken = default) =>
        await dbContext.Set<Tag>().AsNoTracking()
            .Where(tag => tag.IsActive)
            .OrderBy(tag => tag.Name)
            .ToArrayAsync(cancellationToken);

    public async Task AddAndSaveAsync(Tag tag, CancellationToken cancellationToken = default)
    {
        await dbContext.Set<Tag>().AddAsync(tag, cancellationToken);
        await dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task UpdateAndSaveAsync(Tag tag, CancellationToken cancellationToken = default)
    {
        dbContext.Set<Tag>().Update(tag);
        await dbContext.SaveChangesAsync(cancellationToken);
    }
}
