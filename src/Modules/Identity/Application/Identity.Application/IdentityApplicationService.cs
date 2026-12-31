using Framework.Application;
using Framework.Application.Contracts;
using Framework.Domain;
using Identity.Application.Contracts;
using Identity.Application.Contracts.Security;
using Identity.Application.Contracts.Users;
using Identity.Domain.Users;

namespace Identity.Application;

public sealed class IdentityApplicationService(
    IUserRepository userRepository,
    IPasswordHashingService passwordHashingService)
    : ApplicationService, IIdentityApplicationService
{
    public async Task<OperationResult<UserDto>> RegisterAsync(
        RegisterUserRequest request,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        if (string.IsNullOrWhiteSpace(request.Password) || request.Password.Length < 10)
            return OperationResult<UserDto>.Failure("Password must contain at least 10 characters.");

        var email = request.Email?.Trim();
        if (string.IsNullOrWhiteSpace(email) || !IsValidEmail(email))
            return OperationResult<UserDto>.Failure("A valid email address is required.");

        var normalizedEmail = email.ToUpperInvariant();
        if (await userRepository.GetByNormalizedEmailAsync(normalizedEmail, cancellationToken) is not null)
            return OperationResult<UserDto>.Failure("An account with this email address already exists.");

        try
        {
            var user = User.Create(
                request.DisplayName,
                email,
                passwordHashingService.Hash(request.Password),
                request.PhoneNumber);

            await userRepository.AddAndSaveAsync(user, cancellationToken);
            return OperationResult<UserDto>.Success(ToDto(user));
        }
        catch (DomainException exception)
        {
            return OperationResult<UserDto>.Failure(exception.Message);
        }
    }

    public async Task<OperationResult<AuthenticatedUserDto>> AuthenticateAsync(
        LoginRequest request,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        var email = request.Email?.Trim();
        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(request.Password))
            return OperationResult<AuthenticatedUserDto>.Failure("Email or password is incorrect.");

        var user = await userRepository.GetByNormalizedEmailAsync(
            email.ToUpperInvariant(),
            cancellationToken);

        if (user is null ||
            !user.IsActive ||
            !passwordHashingService.Verify(request.Password, user.PasswordHash))
        {
            return OperationResult<AuthenticatedUserDto>.Failure("Email or password is incorrect.");
        }

        return OperationResult<AuthenticatedUserDto>.Success(
            new AuthenticatedUserDto(ToDto(user), user.SecurityStamp));
    }

    public async Task<UserDto?> GetUserByIdAsync(
        Guid userId,
        CancellationToken cancellationToken = default)
    {
        var user = await userRepository.GetByIdAsync(userId, cancellationToken);
        return user is null ? null : ToDto(user);
    }

    public async Task<OperationResult<UserDto>> UpdateProfileAsync(
        Guid userId,
        ProfileUpdateRequest request,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        var user = await userRepository.GetByIdAsync(userId, cancellationToken);
        if (user is null || !user.IsActive)
            return OperationResult<UserDto>.Failure("The user account could not be found.");

        try
        {
            user.UpdateProfile(request.DisplayName, request.PhoneNumber);
            await userRepository.UpdateAndSaveAsync(user, cancellationToken);
            return OperationResult<UserDto>.Success(ToDto(user));
        }
        catch (DomainException exception)
        {
            return OperationResult<UserDto>.Failure(exception.Message);
        }
    }

    public async Task<bool> ValidateSessionAsync(
        Guid userId,
        string securityStamp,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(securityStamp))
            return false;

        var user = await userRepository.GetByIdAsync(userId, cancellationToken);
        return user is not null &&
               user.IsActive &&
               string.Equals(user.SecurityStamp, securityStamp, StringComparison.Ordinal);
    }

    private static bool IsValidEmail(string email) =>
        System.Net.Mail.MailAddress.TryCreate(email, out var address) &&
        string.Equals(address.Address, email, StringComparison.OrdinalIgnoreCase);

    private static UserDto ToDto(User user) =>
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
}
