using Authors.Application.Contracts;
using Authors.Domain.Authors;
using Microsoft.EntityFrameworkCore;

namespace Authors.Infrastructure.Persistence.Repositories;

public sealed class AuthorsRepository(AuthorsDbContext dbContext)
    : Framework.Infrastructure.RepositoryBase<Author>(dbContext), IAuthorsRepository
{
    public Task<bool> SlugExistsAsync(string slug, Guid? excludingId = null, CancellationToken cancellationToken = default) =>
        dbContext.Set<Author>().AnyAsync(author =>
            author.Slug == slug && (!excludingId.HasValue || author.Id != excludingId.Value), cancellationToken);

    public async Task<IReadOnlyCollection<Author>> GetActiveAsync(CancellationToken cancellationToken = default) =>
        await dbContext.Set<Author>().AsNoTracking()
            .Where(author => author.IsActive)
            .OrderBy(author => author.DisplayName)
            .ToArrayAsync(cancellationToken);

    public async Task AddAndSaveAsync(Author author, CancellationToken cancellationToken = default)
    {
        await dbContext.Set<Author>().AddAsync(author, cancellationToken);
        await dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task UpdateAndSaveAsync(Author author, CancellationToken cancellationToken = default)
    {
        dbContext.Set<Author>().Update(author);
        await dbContext.SaveChangesAsync(cancellationToken);
    }
}
