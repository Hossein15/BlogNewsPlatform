using Framework.Application.Contracts;
using Taxonomy.Domain.Categories;

namespace Taxonomy.Application.Contracts.Repositories;

public interface ICategoryRepository : IRepositoryBase<Category>
{
    Task<bool> SlugExistsAsync(string slug, Guid? excludingId = null, CancellationToken cancellationToken = default);
    Task<IReadOnlyCollection<Category>> GetActiveAsync(CancellationToken cancellationToken = default);
    Task AddAndSaveAsync(Category category, CancellationToken cancellationToken = default);
    Task UpdateAndSaveAsync(Category category, CancellationToken cancellationToken = default);
}
