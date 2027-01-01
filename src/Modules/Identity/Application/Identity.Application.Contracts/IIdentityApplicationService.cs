using Framework.Application.Contracts;
using Identity.Application.Contracts.Users;

namespace Identity.Application.Contracts;

public interface IIdentityApplicationService : IApplicationService
{
    Task<OperationResult<UserDto>> RegisterAsync(
        RegisterUserRequest request,
        CancellationToken cancellationToken = default);

    Task<OperationResult<AuthenticatedUserDto>> AuthenticateAsync(
        LoginRequest request,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<UserDto>> GetUsersAsync(
        CancellationToken cancellationToken = default);

    Task<OperationResult<bool>> SetUserActiveAsync(
        Guid userId,
        bool isActive,
        CancellationToken cancellationToken = default);

    Task<OperationResult<bool>> CreateRoleAsync(
        string roleName,
        string? description,
        CancellationToken cancellationToken = default);

    Task<OperationResult<bool>> DeleteRoleAsync(
        string roleName,
        CancellationToken cancellationToken = default);

    Task<UserDto?> GetUserByIdAsync(
        Guid userId,
        CancellationToken cancellationToken = default);

    Task<OperationResult<UserDto>> UpdateProfileAsync(
        Guid userId,
        ProfileUpdateRequest request,
        CancellationToken cancellationToken = default);

    Task<bool> ValidateSessionAsync(
        Guid userId,
        string securityStamp,
        CancellationToken cancellationToken = default);

    Task<OperationResult<bool>> AssignRoleAsync(
        Guid userId,
        string roleName,
        CancellationToken cancellationToken = default);

    Task<OperationResult<bool>> RemoveRoleAsync(
        Guid userId,
        string roleName,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<string>> GetRolesAsync(
        Guid userId,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<string>> GetAvailableRolesAsync(
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<string>> GetRolePermissionsAsync(
        string roleName,
        CancellationToken cancellationToken = default);

    Task<OperationResult<bool>> SetRolePermissionAsync(
        string roleName,
        string permissionKey,
        bool isGranted,
        CancellationToken cancellationToken = default);

    Task<OperationResult<string>> GeneratePasswordResetTokenAsync(
        string email,
        CancellationToken cancellationToken = default);

    Task<OperationResult<bool>> ResetPasswordAsync(
        string email,
        string token,
        string newPassword,
        CancellationToken cancellationToken = default);

    Task<OperationResult<string>> GenerateEmailConfirmationTokenAsync(
        string email,
        CancellationToken cancellationToken = default);

    Task<OperationResult<bool>> ConfirmEmailAsync(
        string userId,
        string token,
        CancellationToken cancellationToken = default);

    Task<OperationResult<string>> GeneratePhoneNumberChangeTokenAsync(
        string userId,
        string phoneNumber,
        CancellationToken cancellationToken = default);

    Task<OperationResult<bool>> ConfirmPhoneNumberAsync(
        string userId,
        string phoneNumber,
        string token,
        CancellationToken cancellationToken = default);

    Task<OperationResult<bool>> RevokeAllSessionsAsync(
        Guid userId,
        CancellationToken cancellationToken = default);
}
