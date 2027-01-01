using Identity.Application;
using Identity.Application.Contracts;
using Identity.Application.Contracts.Users;
using Xunit;

namespace Identity.Application.Tests;

public sealed class IdentityApplicationServiceTests
{
    [Fact]
    public async Task RegisterAsync_ShouldRejectPasswordShorterThanPolicy()
    {
        var gateway = new FakeIdentityGateway();
        var service = new IdentityApplicationService(gateway);

        var result = await service.RegisterAsync(
            new RegisterUserRequest("Test User", "test@example.com", "short"));

        Assert.False(result.Succeeded);
        Assert.False(gateway.RegisterWasCalled);
    }

    [Fact]
    public async Task RegisterAsync_ShouldDelegateValidRegistrationToIdentityGateway()
    {
        var gateway = new FakeIdentityGateway();
        var service = new IdentityApplicationService(gateway);

        var result = await service.RegisterAsync(
            new RegisterUserRequest("Test User", "test@example.com", "StrongPassword123"));

        Assert.True(result.Succeeded);
        Assert.NotNull(result.Value);
        Assert.Equal("test@example.com", result.Value.Email);
        Assert.True(gateway.RegisterWasCalled);
    }

    private sealed class FakeIdentityGateway : IIdentityGateway
    {
        public bool RegisterWasCalled { get; private set; }

        public Task<IdentityGatewayResult<IdentityGatewayUser>> RegisterAsync(
            RegisterUserRequest request,
            CancellationToken cancellationToken = default)
        {
            RegisterWasCalled = true;
            return Task.FromResult(IdentityGatewayResult<IdentityGatewayUser>.Success(
                new IdentityGatewayUser(
                    Guid.NewGuid(),
                    request.DisplayName,
                    request.Email,
                    request.PhoneNumber,
                    false,
                    false,
                    true,
                    false,
                    DateTimeOffset.UtcNow,
                    "test-security-stamp")));
        }

        public Task<IdentityGatewayResult<IdentityGatewayUser>> AuthenticateAsync(
            LoginRequest request,
            CancellationToken cancellationToken = default) =>
            Task.FromResult(IdentityGatewayResult<IdentityGatewayUser>.Failure("Not implemented."));

        public Task<IReadOnlyList<IdentityGatewayUser>> GetUsersAsync(
            CancellationToken cancellationToken = default) =>
            Task.FromResult<IReadOnlyList<IdentityGatewayUser>>([]);

        public Task<IdentityGatewayResult<bool>> SetUserActiveAsync(
            Guid userId,
            bool isActive,
            CancellationToken cancellationToken = default) =>
            Task.FromResult(IdentityGatewayResult<bool>.Success(true));

        public Task<IdentityGatewayResult<bool>> CreateRoleAsync(
            string roleName,
            string? description,
            CancellationToken cancellationToken = default) =>
            Task.FromResult(IdentityGatewayResult<bool>.Success(true));

        public Task<IdentityGatewayResult<bool>> DeleteRoleAsync(
            string roleName,
            CancellationToken cancellationToken = default) =>
            Task.FromResult(IdentityGatewayResult<bool>.Success(true));

        public Task<IdentityGatewayUser?> GetUserByIdAsync(
            Guid userId,
            CancellationToken cancellationToken = default) =>
            Task.FromResult<IdentityGatewayUser?>(null);

        public Task<IdentityGatewayResult<IdentityGatewayUser>> UpdateProfileAsync(
            Guid userId,
            ProfileUpdateRequest request,
            CancellationToken cancellationToken = default) =>
            Task.FromResult(IdentityGatewayResult<IdentityGatewayUser>.Failure("Not implemented."));

        public Task<bool> ValidateSessionAsync(
            Guid userId,
            string securityStamp,
            CancellationToken cancellationToken = default) =>
            Task.FromResult(false);

        public Task<IdentityGatewayResult<bool>> AssignRoleAsync(
            Guid userId,
            string roleName,
            CancellationToken cancellationToken = default) =>
            Task.FromResult(IdentityGatewayResult<bool>.Failure("Not implemented."));

        public Task<IdentityGatewayResult<bool>> RemoveRoleAsync(
            Guid userId,
            string roleName,
            CancellationToken cancellationToken = default) =>
            Task.FromResult(IdentityGatewayResult<bool>.Failure("Not implemented."));

        public Task<IReadOnlyList<string>> GetRolesAsync(
            Guid userId,
            CancellationToken cancellationToken = default) =>
            Task.FromResult<IReadOnlyList<string>>([]);

        public Task<IReadOnlyList<string>> GetAvailableRolesAsync(
            CancellationToken cancellationToken = default) =>
            Task.FromResult<IReadOnlyList<string>>([]);

        public Task<IdentityGatewayResult<IReadOnlyList<string>>> GetRolePermissionsAsync(
            string roleName,
            CancellationToken cancellationToken = default) =>
            Task.FromResult(IdentityGatewayResult<IReadOnlyList<string>>.Success([]));

        public Task<IdentityGatewayResult<bool>> SetRolePermissionAsync(
            string roleName,
            string permissionKey,
            bool isGranted,
            CancellationToken cancellationToken = default) =>
            Task.FromResult(IdentityGatewayResult<bool>.Success(true));

        public Task<IdentityGatewayResult<string>> GeneratePasswordResetTokenAsync(
            string email,
            CancellationToken cancellationToken = default) =>
            Task.FromResult(IdentityGatewayResult<string>.Failure("Not implemented."));

        public Task<IdentityGatewayResult<bool>> ResetPasswordAsync(
            string email,
            string token,
            string newPassword,
            CancellationToken cancellationToken = default) =>
            Task.FromResult(IdentityGatewayResult<bool>.Failure("Not implemented."));

        public Task<IdentityGatewayResult<string>> GenerateEmailConfirmationTokenAsync(
            string email,
            CancellationToken cancellationToken = default) =>
            Task.FromResult(IdentityGatewayResult<string>.Failure("Not implemented."));

        public Task<IdentityGatewayResult<bool>> ConfirmEmailAsync(
            string userId,
            string token,
            CancellationToken cancellationToken = default) =>
            Task.FromResult(IdentityGatewayResult<bool>.Failure("Not implemented."));

        public Task<IdentityGatewayResult<string>> GeneratePhoneNumberChangeTokenAsync(
            string userId,
            string phoneNumber,
            CancellationToken cancellationToken = default) =>
            Task.FromResult(IdentityGatewayResult<string>.Failure("Not implemented."));

        public Task<IdentityGatewayResult<bool>> ConfirmPhoneNumberAsync(
            string userId,
            string phoneNumber,
            string token,
            CancellationToken cancellationToken = default) =>
            Task.FromResult(IdentityGatewayResult<bool>.Failure("Not implemented."));

        public Task<IdentityGatewayResult<bool>> RevokeAllSessionsAsync(
            Guid userId,
            CancellationToken cancellationToken = default) =>
            Task.FromResult(IdentityGatewayResult<bool>.Failure("Not implemented."));
    }
}
