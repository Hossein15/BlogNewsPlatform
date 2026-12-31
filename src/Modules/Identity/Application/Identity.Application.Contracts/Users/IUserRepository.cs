using Framework.Application.Contracts;
using Identity.Domain.Users;

namespace Identity.Application.Contracts.Users;

public interface IUserRepository : IRepositoryBase<User>
{
    Task<User?> GetByNormalizedEmailAsync(
        string normalizedEmail,
        CancellationToken cancellationToken = default);

    Task AddAndSaveAsync(User user, CancellationToken cancellationToken = default);

    Task UpdateAndSaveAsync(User user, CancellationToken cancellationToken = default);
}
