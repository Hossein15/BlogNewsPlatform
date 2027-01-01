using Identity.Application.Contracts.Users;

namespace Identity.Application.Contracts;

public interface IIdentityGateway
{
    Task<IdentityGatewayResult<IdentityGatewayUser>> RegisterAsync(
        RegisterUserRequest request,
        CancellationToken cancellationToken = default);

    Task<IdentityGatewayResult<IdentityGatewayUser>> AuthenticateAsync(
        LoginRequest request,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<IdentityGatewayUser>> GetUsersAsync(
        CancellationToken cancellationToken = default);

    Task<IdentityGatewayResult<bool>> SetUserActiveAsync(
        Guid userId,
        bool isActive,
        CancellationToken cancellationToken = default);

    Task<IdentityGatewayResult<bool>> CreateRoleAsync(
        string roleName,
        string? description,
        CancellationToken cancellationToken = default);

    Task<IdentityGatewayResult<bool>> DeleteRoleAsync(
        string roleName,
        CancellationToken cancellationToken = default);

    Task<IdentityGatewayUser?> GetUserByIdAsync(
        Guid userId,
        CancellationToken cancellationToken = default);

    Task<IdentityGatewayResult<IdentityGatewayUser>> UpdateProfileAsync(
        Guid userId,
        ProfileUpdateRequest request,
        CancellationToken cancellationToken = default);

    Task<bool> ValidateSessionAsync(
        Guid userId,
        string securityStamp,
        CancellationToken cancellationToken = default);

    Task<IdentityGatewayResult<bool>> AssignRoleAsync(
        Guid userId,
        string roleName,
        CancellationToken cancellationToken = default);

    Task<IdentityGatewayResult<bool>> RemoveRoleAsync(
        Guid userId,
        string roleName,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<string>> GetRolesAsync(
        Guid userId,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<string>> GetAvailableRolesAsync(
        CancellationToken cancellationToken = default);

    Task<IdentityGatewayResult<IReadOnlyList<string>>> GetRolePermissionsAsync(
        string roleName,
        CancellationToken cancellationToken = default);

    Task<IdentityGatewayResult<bool>> SetRolePermissionAsync(
        string roleName,
        string permissionKey,
        bool isGranted,
        CancellationToken cancellationToken = default);

    Task<IdentityGatewayResult<string>> GeneratePasswordResetTokenAsync(
        string email,
        CancellationToken cancellationToken = default);

    Task<IdentityGatewayResult<bool>> ResetPasswordAsync(
        string email,
        string token,
        string newPassword,
        CancellationToken cancellationToken = default);

    Task<IdentityGatewayResult<string>> GenerateEmailConfirmationTokenAsync(
        string email,
        CancellationToken cancellationToken = default);

    Task<IdentityGatewayResult<bool>> ConfirmEmailAsync(
        string userId,
        string token,
        CancellationToken cancellationToken = default);

    Task<IdentityGatewayResult<string>> GeneratePhoneNumberChangeTokenAsync(
        string userId,
        string phoneNumber,
        CancellationToken cancellationToken = default);

    Task<IdentityGatewayResult<bool>> ConfirmPhoneNumberAsync(
        string userId,
        string phoneNumber,
        string token,
        CancellationToken cancellationToken = default);

    Task<IdentityGatewayResult<bool>> RevokeAllSessionsAsync(
        Guid userId,
        CancellationToken cancellationToken = default);
}
