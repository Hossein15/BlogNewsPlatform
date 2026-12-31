using Identity.Application.Contracts.Users;
using Identity.Domain.Users;
using Microsoft.EntityFrameworkCore;

namespace Identity.Infrastructure.Persistence.Repositories;

public sealed class UserRepository(IdentityDbContext dbContext)
    : Framework.Infrastructure.RepositoryBase<User>(dbContext), IUserRepository
{
    public Task<User?> GetByNormalizedEmailAsync(
        string normalizedEmail,
        CancellationToken cancellationToken = default) =>
        dbContext.Set<User>().FirstOrDefaultAsync(
            user => user.NormalizedEmail == normalizedEmail,
            cancellationToken);

    public async Task AddAndSaveAsync(User user, CancellationToken cancellationToken = default)
    {
        await dbContext.Set<User>().AddAsync(user, cancellationToken);
        await dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task UpdateAndSaveAsync(User user, CancellationToken cancellationToken = default)
    {
        dbContext.Set<User>().Update(user);
        await dbContext.SaveChangesAsync(cancellationToken);
    }
}
