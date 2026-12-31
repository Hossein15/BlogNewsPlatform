using Identity.Application;
using Identity.Application.Contracts.Users;
using Identity.Application.Contracts.Security;
using Identity.Application.Contracts.Users;
using Identity.Domain.Users;
using Identity.Infrastructure.Security;
using Xunit;

namespace Identity.Application.Tests;

public sealed class IdentityApplicationServiceTests
{
    [Fact]
    public async Task RegisterAndAuthenticate_ShouldSucceed()
    {
        var repository = new FakeUserRepository();
        var service = CreateService(repository);

        var registration = await service.RegisterAsync(
            new RegisterUserRequest("Test User", "test@example.com", "StrongPassword123"));

        Assert.True(registration.Succeeded);
        Assert.NotNull(registration.Value);

        var authentication = await service.AuthenticateAsync(
            new LoginRequest("TEST@example.com", "StrongPassword123"));

        Assert.True(authentication.Succeeded);
        Assert.NotNull(authentication.Value);
        Assert.Equal(registration.Value.Id, authentication.Value.User.Id);
    }

    [Fact]
    public async Task RegisterAsync_ShouldRejectDuplicateEmailIgnoringCase()
    {
        var repository = new FakeUserRepository();
        var service = CreateService(repository);

        var first = await service.RegisterAsync(
            new RegisterUserRequest("First User", "same@example.com", "StrongPassword123"));
        var second = await service.RegisterAsync(
            new RegisterUserRequest("Second User", "SAME@example.com", "StrongPassword123"));

        Assert.True(first.Succeeded);
        Assert.False(second.Succeeded);
    }

    [Fact]
    public async Task RegisterAsync_ShouldRejectShortPassword()
    {
        var service = CreateService(new FakeUserRepository());

        var result = await service.RegisterAsync(
            new RegisterUserRequest("Test User", "short@example.com", "short"));

        Assert.False(result.Succeeded);
    }

    [Fact]
    public async Task ValidateSessionAsync_ShouldRejectSessionAfterAccountDeactivation()
    {
        var repository = new FakeUserRepository();
        var service = CreateService(repository);

        var registration = await service.RegisterAsync(
            new RegisterUserRequest("Test User", "session@example.com", "StrongPassword123"));
        var authentication = await service.AuthenticateAsync(
            new LoginRequest("session@example.com", "StrongPassword123"));

        Assert.True(registration.Succeeded);
        Assert.True(authentication.Succeeded);

        var user = await repository.GetByIdAsync(registration.Value!.Id);
        Assert.NotNull(user);
        user.Deactivate();
        await repository.UpdateAndSaveAsync(user);

        var isSessionValid = await service.ValidateSessionAsync(
            user.Id,
            authentication.Value!.SecurityStamp);

        Assert.False(isSessionValid);
    }

    private static IdentityApplicationService CreateService(FakeUserRepository repository)
    {
        IPasswordHashingService passwordHashingService = new PasswordHashingService();
        return new IdentityApplicationService(repository, passwordHashingService);
    }

    private sealed class FakeUserRepository : IUserRepository
    {
        private readonly Dictionary<Guid, User> _users = [];

        public Task<User?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
            Task.FromResult(_users.GetValueOrDefault(id));

        public Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken = default) =>
            Task.FromResult(_users.ContainsKey(id));

        public Task AddAsync(User aggregate, CancellationToken cancellationToken = default)
        {
            _users.Add(aggregate.Id, aggregate);
            return Task.CompletedTask;
        }

        public void Update(User aggregate) => _users[aggregate.Id] = aggregate;

        public void Remove(User aggregate) => _users.Remove(aggregate.Id);

        public Task<User?> GetByNormalizedEmailAsync(
            string normalizedEmail,
            CancellationToken cancellationToken = default) =>
            Task.FromResult(_users.Values.FirstOrDefault(
                user => user.NormalizedEmail == normalizedEmail));

        public Task AddAndSaveAsync(User user, CancellationToken cancellationToken = default)
        {
            _users.Add(user.Id, user);
            return Task.CompletedTask;
        }

        public Task UpdateAndSaveAsync(User user, CancellationToken cancellationToken = default)
        {
            _users[user.Id] = user;
            return Task.CompletedTask;
        }
    }
}
