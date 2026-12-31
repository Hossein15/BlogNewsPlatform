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
}
