using Framework.Application.Contracts;
using Identity.Application.Contracts.Users;
namespace Identity.Application.Contracts;
public interface IIdentityApplicationService : IApplicationService
{
 Task<OperationResult<UserDto>> RegisterAsync(RegisterUserRequest request,CancellationToken cancellationToken=default);
 Task<UserDto?> GetUserByIdAsync(Guid userId,CancellationToken cancellationToken=default);
}