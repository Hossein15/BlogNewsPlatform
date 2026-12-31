using Framework.Application;
using Framework.Application.Contracts;
using Framework.Domain;
using Identity.Application.Contracts;
using Identity.Application.Contracts.Security;
using Identity.Application.Contracts.Users;
using Identity.Domain.Users;
namespace Identity.Application;
public sealed class IdentityApplicationService(IUserRepository userRepository,IPasswordHashingService passwordHashingService) : ApplicationService,IIdentityApplicationService
{
 public async Task<OperationResult<UserDto>> RegisterAsync(RegisterUserRequest request,CancellationToken cancellationToken=default)
 {
  ArgumentNullException.ThrowIfNull(request);
  if(string.IsNullOrWhiteSpace(request.Password)||request.Password.Length<10) return OperationResult<UserDto>.Failure("Password must contain at least 10 characters.");
  var email=request.Email?.Trim();
  if(string.IsNullOrWhiteSpace(email)||!email.Contains('@')) return OperationResult<UserDto>.Failure("A valid email address is required.");
  var normalizedEmail=email.ToUpperInvariant();
  if(await userRepository.GetByNormalizedEmailAsync(normalizedEmail,cancellationToken) is not null) return OperationResult<UserDto>.Failure("An account with this email address already exists.");
  try {
   var user=User.Create(request.DisplayName,email,passwordHashingService.Hash(request.Password),request.PhoneNumber);
   await userRepository.AddAndSaveAsync(user,cancellationToken);
   return OperationResult<UserDto>.Success(ToDto(user));
  } catch(DomainException exception) { return OperationResult<UserDto>.Failure(exception.Message); }
 }
 public async Task<UserDto?> GetUserByIdAsync(Guid userId,CancellationToken cancellationToken=default)
 { var user=await userRepository.GetByIdAsync(userId,cancellationToken); return user is null?null:ToDto(user); }
 private static UserDto ToDto(User user)=>new(user.Id,user.DisplayName,user.Email,user.PhoneNumber,user.EmailConfirmed,user.PhoneNumberConfirmed,user.IsActive,user.CreatedOnUtc);
}