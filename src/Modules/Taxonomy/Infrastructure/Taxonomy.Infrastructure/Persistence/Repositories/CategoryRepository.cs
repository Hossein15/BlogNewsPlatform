using Microsoft.EntityFrameworkCore;
using Taxonomy.Application.Contracts.Repositories;
using Taxonomy.Domain.Categories;

namespace Taxonomy.Infrastructure.Persistence.Repositories;

public sealed class CategoryRepository(TaxonomyDbContext dbContext)
    : Framework.Infrastructure.RepositoryBase<Category>(dbContext), ICategoryRepository
{
    public Task<bool> SlugExistsAsync(string slug, Guid? excludingId = null, CancellationToken cancellationToken = default) =>
        dbContext.Set<Category>().AnyAsync(category =>
            category.Slug == slug && (!excludingId.HasValue || category.Id != excludingId.Value), cancellationToken);

    public async Task<IReadOnlyCollection<Category>> GetActiveAsync(CancellationToken cancellationToken = default) =>
        await dbContext.Set<Category>().AsNoTracking()
            .Where(category => category.IsActive)
            .OrderBy(category => category.Name)
            .ToArrayAsync(cancellationToken);

    public async Task AddAndSaveAsync(Category category, CancellationToken cancellationToken = default)
    {
        await dbContext.Set<Category>().AddAsync(category, cancellationToken);
        await dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task UpdateAndSaveAsync(Category category, CancellationToken cancellationToken = default)
    {
        dbContext.Set<Category>().Update(category);
        await dbContext.SaveChangesAsync(cancellationToken);
    }
}
