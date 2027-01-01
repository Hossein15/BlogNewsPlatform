using Framework.Application;
using Framework.Application.Contracts;
using Identity.Application.Contracts;
using Identity.Application.Contracts.Users;

namespace Identity.Application;

public sealed class IdentityApplicationService(IIdentityGateway identityGateway)
    : ApplicationService, IIdentityApplicationService
{
    public async Task<OperationResult<UserDto>> RegisterAsync(
        RegisterUserRequest request,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        if (string.IsNullOrWhiteSpace(request.DisplayName) ||
            request.DisplayName.Trim().Length is < 2 or > 160)
        {
            return OperationResult<UserDto>.Failure("Display name must contain between 2 and 160 characters.");
        }

        if (string.IsNullOrWhiteSpace(request.Email) || !IsValidEmail(request.Email.Trim()))
            return OperationResult<UserDto>.Failure("A valid email address is required.");

        if (string.IsNullOrWhiteSpace(request.Password) || request.Password.Length < 10)
            return OperationResult<UserDto>.Failure("Password must contain at least 10 characters.");

        var result = await identityGateway.RegisterAsync(request, cancellationToken);
        return result.Succeeded && result.Value is not null
            ? OperationResult<UserDto>.Success(ToDto(result.Value))
            : OperationResult<UserDto>.Failure(JoinErrors(result.Errors));
    }

    public async Task<OperationResult<AuthenticatedUserDto>> AuthenticateAsync(
        LoginRequest request,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        if (string.IsNullOrWhiteSpace(request.Identifier) || string.IsNullOrWhiteSpace(request.Password))
            return OperationResult<AuthenticatedUserDto>.Failure("Email, phone number, or password is incorrect.");

        var result = await identityGateway.AuthenticateAsync(request, cancellationToken);
        return result.Succeeded && result.Value is not null
            ? OperationResult<AuthenticatedUserDto>.Success(
                new AuthenticatedUserDto(ToDto(result.Value), result.Value.SecurityStamp))
            : OperationResult<AuthenticatedUserDto>.Failure(JoinErrors(result.Errors));
    }

    public async Task<IReadOnlyList<UserDto>> GetUsersAsync(
        CancellationToken cancellationToken = default)
    {
        var users = await identityGateway.GetUsersAsync(cancellationToken);
        return users.Select(ToDto).ToArray();
    }

    public Task<OperationResult<bool>> SetUserActiveAsync(
        Guid userId,
        bool isActive,
        CancellationToken cancellationToken = default) =>
        MapResult(identityGateway.SetUserActiveAsync(userId, isActive, cancellationToken));

    public async Task<OperationResult<bool>> CreateRoleAsync(
        string roleName,
        string? description,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(roleName) ||
            roleName.Trim().Length is < 2 or > 50 ||
            roleName.Trim().Any(character => !char.IsLetterOrDigit(character) && character is not '-' and not '_'))
        {
            return OperationResult<bool>.Failure("Role name must be 2-50 characters and contain only letters, numbers, hyphens, or underscores.");
        }

        if (description?.Length > 500)
            return OperationResult<bool>.Failure("Role description cannot exceed 500 characters.");

        return await MapResult(identityGateway.CreateRoleAsync(roleName.Trim(), description, cancellationToken));
    }

    public Task<OperationResult<bool>> DeleteRoleAsync(
        string roleName,
        CancellationToken cancellationToken = default) =>
        MapResult(identityGateway.DeleteRoleAsync(roleName, cancellationToken));

    public async Task<UserDto?> GetUserByIdAsync(
        Guid userId,
        CancellationToken cancellationToken = default)
    {
        var user = await identityGateway.GetUserByIdAsync(userId, cancellationToken);
        return user is null ? null : ToDto(user);
    }

    public async Task<OperationResult<UserDto>> UpdateProfileAsync(
        Guid userId,
        ProfileUpdateRequest request,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        var result = await identityGateway.UpdateProfileAsync(userId, request, cancellationToken);

        return result.Succeeded && result.Value is not null
            ? OperationResult<UserDto>.Success(ToDto(result.Value))
            : OperationResult<UserDto>.Failure(JoinErrors(result.Errors));
    }

    public Task<bool> ValidateSessionAsync(
        Guid userId,
        string securityStamp,
        CancellationToken cancellationToken = default) =>
        identityGateway.ValidateSessionAsync(userId, securityStamp, cancellationToken);

    public Task<OperationResult<bool>> AssignRoleAsync(
        Guid userId,
        string roleName,
        CancellationToken cancellationToken = default) =>
        MapResult(identityGateway.AssignRoleAsync(userId, roleName, cancellationToken));

    public Task<OperationResult<bool>> RemoveRoleAsync(
        Guid userId,
        string roleName,
        CancellationToken cancellationToken = default) =>
        MapResult(identityGateway.RemoveRoleAsync(userId, roleName, cancellationToken));

    public Task<IReadOnlyList<string>> GetRolesAsync(
        Guid userId,
        CancellationToken cancellationToken = default) =>
        identityGateway.GetRolesAsync(userId, cancellationToken);

    public Task<IReadOnlyList<string>> GetAvailableRolesAsync(
        CancellationToken cancellationToken = default) =>
        identityGateway.GetAvailableRolesAsync(cancellationToken);

    public async Task<IReadOnlyList<string>> GetRolePermissionsAsync(
        string roleName,
        CancellationToken cancellationToken = default)
    {
        var result = await identityGateway.GetRolePermissionsAsync(roleName, cancellationToken);

        if (!result.Succeeded)
            throw new InvalidOperationException(JoinErrors(result.Errors));

        return result.Value ?? Array.Empty<string>();
    }

    public Task<OperationResult<bool>> SetRolePermissionAsync(
        string roleName,
        string permissionKey,
        bool isGranted,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(roleName) || string.IsNullOrWhiteSpace(permissionKey) || permissionKey.Length > 128)
            return Task.FromResult(OperationResult<bool>.Failure("A valid role and permission are required."));

        return MapResult(identityGateway.SetRolePermissionAsync(
            roleName.Trim(), permissionKey.Trim(), isGranted, cancellationToken));
    }

    public Task<OperationResult<string>> GeneratePasswordResetTokenAsync(
        string email,
        CancellationToken cancellationToken = default) =>
        MapResult(identityGateway.GeneratePasswordResetTokenAsync(email, cancellationToken));

    public Task<OperationResult<bool>> ResetPasswordAsync(
        string email,
        string token,
        string newPassword,
        CancellationToken cancellationToken = default) =>
        MapResult(identityGateway.ResetPasswordAsync(email, token, newPassword, cancellationToken));

    public Task<OperationResult<string>> GenerateEmailConfirmationTokenAsync(
        string email,
        CancellationToken cancellationToken = default) =>
        MapResult(identityGateway.GenerateEmailConfirmationTokenAsync(email, cancellationToken));

    public Task<OperationResult<bool>> ConfirmEmailAsync(
        string userId,
        string token,
        CancellationToken cancellationToken = default) =>
        MapResult(identityGateway.ConfirmEmailAsync(userId, token, cancellationToken));

    public Task<OperationResult<string>> GeneratePhoneNumberChangeTokenAsync(
        string userId,
        string phoneNumber,
        CancellationToken cancellationToken = default) =>
        MapResult(identityGateway.GeneratePhoneNumberChangeTokenAsync(userId, phoneNumber, cancellationToken));

    public Task<OperationResult<bool>> ConfirmPhoneNumberAsync(
        string userId,
        string phoneNumber,
        string token,
        CancellationToken cancellationToken = default) =>
        MapResult(identityGateway.ConfirmPhoneNumberAsync(userId, phoneNumber, token, cancellationToken));

    public Task<OperationResult<bool>> RevokeAllSessionsAsync(
        Guid userId,
        CancellationToken cancellationToken = default) =>
        MapResult(identityGateway.RevokeAllSessionsAsync(userId, cancellationToken));

    private static Task<OperationResult<T>> MapResult<T>(Task<IdentityGatewayResult<T>> operation) =>
        MapResultAsync(operation);

    private static async Task<OperationResult<T>> MapResultAsync<T>(
        Task<IdentityGatewayResult<T>> operation)
    {
        var result = await operation;
        return result.Succeeded && result.Value is not null
            ? OperationResult<T>.Success(result.Value)
            : OperationResult<T>.Failure(JoinErrors(result.Errors));
    }

    private static UserDto ToDto(IdentityGatewayUser user) =>
        new(
            user.Id,
            user.DisplayName,
            user.Email,
            user.PhoneNumber,
            user.EmailConfirmed,
            user.PhoneNumberConfirmed,
            user.IsActive,
            user.IsAdministrator,
            user.CreatedOnUtc);

    private static string JoinErrors(IReadOnlyList<string> errors) =>
        errors.Count == 0 ? "The identity operation could not be completed." : string.Join(" ", errors);

    private static bool IsValidEmail(string email) =>
        System.Net.Mail.MailAddress.TryCreate(email, out var address) &&
        string.Equals(address.Address, email, StringComparison.OrdinalIgnoreCase);
}
