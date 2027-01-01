using Identity.Application.Contracts;
using Identity.Application.Contracts.Users;
using Identity.Infrastructure.Persistence;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Identity.Infrastructure.Security;

public sealed class IdentityGateway(
    UserManager<ApplicationUser> userManager,
    RoleManager<ApplicationRole> roleManager,
    SignInManager<ApplicationUser> signInManager) : IIdentityGateway
{
    private const string CustomerRole = "Customer";
    private const string AdministratorRole = "Administrator";
    private static readonly (string Name, string Description)[] BuiltInRoles =
    [
        (CustomerRole, "Registered customer account"),
        (AdministratorRole, "Full platform administration"),
        ("Author", "Creates and manages own articles"),
        ("Editor", "Reviews and edits editorial content"),
        ("Moderator", "Moderates user-generated content")
    ];

    public async Task<IdentityGatewayResult<IdentityGatewayUser>> RegisterAsync(
        RegisterUserRequest request,
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var user = new ApplicationUser
        {
            Id = Guid.NewGuid(),
            UserName = request.Email.Trim(),
            Email = request.Email.Trim(),
            DisplayName = request.DisplayName.Trim(),
            PhoneNumber = string.IsNullOrWhiteSpace(request.PhoneNumber)
                ? null
                : request.PhoneNumber.Trim(),
            IsActive = true,
            EmailConfirmed = false,
            PhoneNumberConfirmed = false
        };

        var createResult = await userManager.CreateAsync(user, request.Password);
        if (!createResult.Succeeded)
            return Failure<IdentityGatewayUser>(createResult);

        var roleResult = await EnsureRoleAsync(CustomerRole, "Registered customer account", true);
        if (!roleResult.Succeeded)
        {
            await userManager.DeleteAsync(user);
            return Failure<IdentityGatewayUser>(roleResult);
        }

        var addRoleResult = await userManager.AddToRoleAsync(user, CustomerRole);
        if (!addRoleResult.Succeeded)
        {
            await userManager.DeleteAsync(user);
            return Failure<IdentityGatewayUser>(addRoleResult);
        }

        return IdentityGatewayResult<IdentityGatewayUser>.Success(
            await MapUserAsync(user));
    }

    public async Task<IdentityGatewayResult<IdentityGatewayUser>> AuthenticateAsync(
        LoginRequest request,
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var identifier = request.Identifier.Trim();
        var user = await userManager.FindByEmailAsync(identifier);

        if (user is null)
        {
            var normalizedPhone = identifier;
            user = await userManager.Users.FirstOrDefaultAsync(
                candidate => candidate.PhoneNumber == normalizedPhone,
                cancellationToken);
        }

        if (user is null || !user.IsActive)
            return IdentityGatewayResult<IdentityGatewayUser>.Failure("Email, phone number, or password is incorrect.");

        var signInResult = await signInManager.CheckPasswordSignInAsync(
            user,
            request.Password,
            lockoutOnFailure: true);

        if (signInResult.IsLockedOut)
            return IdentityGatewayResult<IdentityGatewayUser>.Failure("The account is temporarily locked. Try again later.");

        if (!signInResult.Succeeded)
            return IdentityGatewayResult<IdentityGatewayUser>.Failure("Email, phone number, or password is incorrect.");

        return IdentityGatewayResult<IdentityGatewayUser>.Success(
            await MapUserAsync(user));
    }

    public async Task<IReadOnlyList<IdentityGatewayUser>> GetUsersAsync(
        CancellationToken cancellationToken = default)
    {
        var users = await userManager.Users
            .AsNoTracking()
            .OrderByDescending(user => user.CreatedOnUtc)
            .ToListAsync(cancellationToken);

        var results = new List<IdentityGatewayUser>(users.Count);
        foreach (var user in users)
            results.Add(await MapUserAsync(user));

        return results;
    }

    public async Task<IdentityGatewayResult<bool>> SetUserActiveAsync(
        Guid userId,
        bool isActive,
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var user = await userManager.FindByIdAsync(userId.ToString());
        if (user is null)
            return IdentityGatewayResult<bool>.Failure("The user account could not be found.");

        if (user.IsActive == isActive)
            return IdentityGatewayResult<bool>.Success(true);

        if (!isActive && await userManager.IsInRoleAsync(user, AdministratorRole))
        {
            var administrators = await userManager.GetUsersInRoleAsync(AdministratorRole);
            if (administrators.Count(candidate => candidate.IsActive) <= 1)
                return IdentityGatewayResult<bool>.Failure("The last active administrator cannot be deactivated.");
        }

        user.IsActive = isActive;
        var updateResult = await userManager.UpdateAsync(user);
        if (!updateResult.Succeeded)
            return Failure<bool>(updateResult);

        var stampResult = await userManager.UpdateSecurityStampAsync(user);
        return stampResult.Succeeded
            ? IdentityGatewayResult<bool>.Success(true)
            : Failure<bool>(stampResult);
    }

    public async Task<IdentityGatewayResult<bool>> CreateRoleAsync(
        string roleName,
        string? description,
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var normalizedName = roleName.Trim();
        if (await roleManager.RoleExistsAsync(normalizedName))
            return IdentityGatewayResult<bool>.Failure("A role with this name already exists.");

        var result = await roleManager.CreateAsync(new ApplicationRole
        {
            Name = normalizedName,
            Description = string.IsNullOrWhiteSpace(description) ? null : description.Trim(),
            IsSystemRole = false
        });

        return result.Succeeded
            ? IdentityGatewayResult<bool>.Success(true)
            : Failure<bool>(result);
    }

    public async Task<IdentityGatewayResult<bool>> DeleteRoleAsync(
        string roleName,
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var role = await roleManager.FindByNameAsync(roleName.Trim());
        if (role is null)
            return IdentityGatewayResult<bool>.Failure("The role could not be found.");

        if (role.IsSystemRole)
            return IdentityGatewayResult<bool>.Failure("System roles cannot be deleted.");

        var usersInRole = await userManager.GetUsersInRoleAsync(role.Name!);
        if (usersInRole.Count > 0)
            return IdentityGatewayResult<bool>.Failure("A role assigned to users cannot be deleted.");

        var result = await roleManager.DeleteAsync(role);
        return result.Succeeded
            ? IdentityGatewayResult<bool>.Success(true)
            : Failure<bool>(result);
    }

    public async Task<IdentityGatewayUser?> GetUserByIdAsync(
        Guid userId,
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var user = await userManager.FindByIdAsync(userId.ToString());
        return user is null ? null : await MapUserAsync(user);
    }

    public async Task<IdentityGatewayResult<IdentityGatewayUser>> UpdateProfileAsync(
        Guid userId,
        ProfileUpdateRequest request,
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var user = await userManager.FindByIdAsync(userId.ToString());

        if (user is null || !user.IsActive)
            return IdentityGatewayResult<IdentityGatewayUser>.Failure("The user account could not be found.");

        if (string.IsNullOrWhiteSpace(request.DisplayName))
            return IdentityGatewayResult<IdentityGatewayUser>.Failure("Display name is required.");

        user.DisplayName = request.DisplayName.Trim();
        user.PhoneNumber = string.IsNullOrWhiteSpace(request.PhoneNumber)
            ? null
            : request.PhoneNumber.Trim();

        var updateResult = await userManager.UpdateAsync(user);
        return updateResult.Succeeded
            ? IdentityGatewayResult<IdentityGatewayUser>.Success(await MapUserAsync(user))
            : Failure<IdentityGatewayUser>(updateResult);
    }

    public async Task<bool> ValidateSessionAsync(
        Guid userId,
        string securityStamp,
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var user = await userManager.FindByIdAsync(userId.ToString());

        return user is not null &&
               user.IsActive &&
               !string.IsNullOrWhiteSpace(user.SecurityStamp) &&
               string.Equals(user.SecurityStamp, securityStamp, StringComparison.Ordinal);
    }

    public async Task<IdentityGatewayResult<bool>> AssignRoleAsync(
        Guid userId,
        string roleName,
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var user = await userManager.FindByIdAsync(userId.ToString());
        if (user is null)
            return IdentityGatewayResult<bool>.Failure("The user account could not be found.");

        var normalizedRoleName = roleName.Trim();
        if (string.Equals(normalizedRoleName, AdministratorRole, StringComparison.OrdinalIgnoreCase))
        {
            return IdentityGatewayResult<bool>.Failure(
                "The Administrator role cannot be assigned through user role management.");
        }

        var role = await roleManager.FindByNameAsync(normalizedRoleName);
        if (role is null)
            return IdentityGatewayResult<bool>.Failure("The selected role does not exist.");

        if (await userManager.IsInRoleAsync(user, role.Name!))
            return IdentityGatewayResult<bool>.Success(true);

        var result = await userManager.AddToRoleAsync(user, role.Name!);
        if (!result.Succeeded)
            return Failure<bool>(result);

        var stampResult = await userManager.UpdateSecurityStampAsync(user);
        return stampResult.Succeeded
            ? IdentityGatewayResult<bool>.Success(true)
            : Failure<bool>(stampResult);
    }

    public async Task<IdentityGatewayResult<bool>> RemoveRoleAsync(
        Guid userId,
        string roleName,
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var user = await userManager.FindByIdAsync(userId.ToString());
        if (user is null)
            return IdentityGatewayResult<bool>.Failure("The user account could not be found.");

        var normalizedRoleName = roleName.Trim();
        if (string.Equals(normalizedRoleName, AdministratorRole, StringComparison.OrdinalIgnoreCase) &&
            user.IsActive &&
            await userManager.IsInRoleAsync(user, AdministratorRole))
        {
            var administrators = await userManager.GetUsersInRoleAsync(AdministratorRole);
            if (administrators.Count(candidate => candidate.IsActive) <= 1)
                return IdentityGatewayResult<bool>.Failure("The last active administrator cannot be removed.");
        }

        var result = await userManager.RemoveFromRoleAsync(user, normalizedRoleName);
        if (!result.Succeeded)
            return Failure<bool>(result);

        var stampResult = await userManager.UpdateSecurityStampAsync(user);
        return stampResult.Succeeded
            ? IdentityGatewayResult<bool>.Success(true)
            : Failure<bool>(stampResult);
    }

    public async Task<IReadOnlyList<string>> GetRolesAsync(
        Guid userId,
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var user = await userManager.FindByIdAsync(userId.ToString());
        return user is null ? Array.Empty<string>() : (await userManager.GetRolesAsync(user)).ToArray();
    }

    public async Task<IReadOnlyList<string>> GetAvailableRolesAsync(
        CancellationToken cancellationToken = default)
    {
        foreach (var role in BuiltInRoles)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var result = await EnsureRoleAsync(role.Name, role.Description, true);
            if (!result.Succeeded)
                throw new InvalidOperationException(string.Join(" ", result.Errors.Select(error => error.Description)));
        }

        return await roleManager.Roles
            .AsNoTracking()
            .OrderBy(role => role.Name)
            .Select(role => role.Name!)
            .ToListAsync(cancellationToken);
    }

    public async Task<IdentityGatewayResult<IReadOnlyList<string>>> GetRolePermissionsAsync(
        string roleName,
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var role = await roleManager.FindByNameAsync(roleName.Trim());
        if (role is null)
            return IdentityGatewayResult<IReadOnlyList<string>>.Failure("The role could not be found.");

        var claims = await roleManager.GetClaimsAsync(role);
        var permissions = claims
            .Where(claim => string.Equals(claim.Type, "permission", StringComparison.Ordinal))
            .Select(claim => claim.Value)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .OrderBy(value => value)
            .ToArray();

        return IdentityGatewayResult<IReadOnlyList<string>>.Success(permissions);
    }

    public async Task<IdentityGatewayResult<bool>> SetRolePermissionAsync(
        string roleName,
        string permissionKey,
        bool isGranted,
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var role = await roleManager.FindByNameAsync(roleName.Trim());
        if (role is null)
            return IdentityGatewayResult<bool>.Failure("The role could not be found.");

        if (string.Equals(role.Name, AdministratorRole, StringComparison.OrdinalIgnoreCase))
        {
            return IdentityGatewayResult<bool>.Failure(
                "The Administrator role has full access and its permissions cannot be changed individually.");
        }

        var claims = await roleManager.GetClaimsAsync(role);
        var matchingClaims = claims
            .Where(claim => string.Equals(claim.Type, "permission", StringComparison.Ordinal) &&
                            string.Equals(claim.Value, permissionKey, StringComparison.OrdinalIgnoreCase))
            .ToArray();

        var permissionsChanged = false;

        if (isGranted && matchingClaims.Length == 0)
        {
            var addResult = await roleManager.AddClaimAsync(
                role,
                new System.Security.Claims.Claim("permission", permissionKey));
            if (!addResult.Succeeded)
                return Failure<bool>(addResult);

            permissionsChanged = true;
        }

        if (!isGranted && matchingClaims.Length > 0)
        {
            foreach (var claim in matchingClaims)
            {
                var removeResult = await roleManager.RemoveClaimAsync(role, claim);
                if (!removeResult.Succeeded)
                    return Failure<bool>(removeResult);
            }

            permissionsChanged = true;
        }

        return permissionsChanged
            ? await RefreshRoleMembersSecurityStampsAsync(role, cancellationToken)
            : IdentityGatewayResult<bool>.Success(true);
    }

    private async Task<IdentityGatewayResult<bool>> RefreshRoleMembersSecurityStampsAsync(
        ApplicationRole role,
        CancellationToken cancellationToken)
    {
        var users = await userManager.GetUsersInRoleAsync(role.Name!);
        foreach (var user in users)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var result = await userManager.UpdateSecurityStampAsync(user);
            if (!result.Succeeded)
                return Failure<bool>(result);
        }

        return IdentityGatewayResult<bool>.Success(true);
    }

    public async Task<IdentityGatewayResult<string>> GeneratePasswordResetTokenAsync(
        string email,
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var user = await userManager.FindByEmailAsync(email.Trim());
        if (user is null || !user.IsActive)
            return IdentityGatewayResult<string>.Failure("The account could not be found.");

        return IdentityGatewayResult<string>.Success(
            await userManager.GeneratePasswordResetTokenAsync(user));
    }

    public async Task<IdentityGatewayResult<bool>> ResetPasswordAsync(
        string email,
        string token,
        string newPassword,
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var user = await userManager.FindByEmailAsync(email.Trim());
        if (user is null || !user.IsActive)
            return IdentityGatewayResult<bool>.Failure("The account could not be found.");

        var result = await userManager.ResetPasswordAsync(user, token, newPassword);
        return result.Succeeded
            ? IdentityGatewayResult<bool>.Success(true)
            : Failure<bool>(result);
    }

    public async Task<IdentityGatewayResult<string>> GenerateEmailConfirmationTokenAsync(
        string email,
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var user = await userManager.FindByEmailAsync(email.Trim());
        if (user is null || !user.IsActive)
            return IdentityGatewayResult<string>.Failure("The account could not be found.");

        return IdentityGatewayResult<string>.Success(
            await userManager.GenerateEmailConfirmationTokenAsync(user));
    }

    public async Task<IdentityGatewayResult<bool>> ConfirmEmailAsync(
        string userId,
        string token,
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var user = await userManager.FindByIdAsync(userId);
        if (user is null)
            return IdentityGatewayResult<bool>.Failure("The account could not be found.");

        var result = await userManager.ConfirmEmailAsync(user, token);
        return result.Succeeded
            ? IdentityGatewayResult<bool>.Success(true)
            : Failure<bool>(result);
    }

    public async Task<IdentityGatewayResult<string>> GeneratePhoneNumberChangeTokenAsync(
        string userId,
        string phoneNumber,
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var user = await userManager.FindByIdAsync(userId);
        if (user is null)
            return IdentityGatewayResult<string>.Failure("The account could not be found.");

        return IdentityGatewayResult<string>.Success(
            await userManager.GenerateChangePhoneNumberTokenAsync(user, phoneNumber));
    }

    public async Task<IdentityGatewayResult<bool>> ConfirmPhoneNumberAsync(
        string userId,
        string phoneNumber,
        string token,
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var user = await userManager.FindByIdAsync(userId);
        if (user is null)
            return IdentityGatewayResult<bool>.Failure("The account could not be found.");

        var result = await userManager.ChangePhoneNumberAsync(user, phoneNumber, token);
        return result.Succeeded
            ? IdentityGatewayResult<bool>.Success(true)
            : Failure<bool>(result);
    }

    public async Task<IdentityGatewayResult<bool>> RevokeAllSessionsAsync(
        Guid userId,
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var user = await userManager.FindByIdAsync(userId.ToString());
        if (user is null)
            return IdentityGatewayResult<bool>.Failure("The user account could not be found.");

        var result = await userManager.UpdateSecurityStampAsync(user);
        return result.Succeeded
            ? IdentityGatewayResult<bool>.Success(true)
            : Failure<bool>(result);
    }

    private async Task<IdentityGatewayUser> MapUserAsync(ApplicationUser user)
    {
        var roles = await userManager.GetRolesAsync(user);
        return new IdentityGatewayUser(
            user.Id,
            user.DisplayName,
            user.Email ?? string.Empty,
            user.PhoneNumber,
            user.EmailConfirmed,
            user.PhoneNumberConfirmed,
            user.IsActive,
            roles.Contains(AdministratorRole, StringComparer.OrdinalIgnoreCase),
            user.CreatedOnUtc,
            user.SecurityStamp ?? string.Empty);
    }

    private async Task<IdentityResult> EnsureRoleAsync(
        string roleName,
        string? description,
        bool isSystemRole)
    {
        var role = await roleManager.FindByNameAsync(roleName);
        if (role is not null)
            return IdentityResult.Success;

        return await roleManager.CreateAsync(new ApplicationRole
        {
            Name = roleName,
            Description = description,
            IsSystemRole = isSystemRole
        });
    }

    private static IdentityGatewayResult<T> Failure<T>(IdentityResult result) =>
        IdentityGatewayResult<T>.Failure(result.Errors.Select(error => error.Description).ToArray());

    private static IdentityGatewayResult<T> Failure<T>(IdentityGatewayResult<bool> result) =>
        IdentityGatewayResult<T>.Failure(result.Errors.ToArray());
}
