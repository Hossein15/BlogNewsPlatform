namespace Identity.Application.Contracts.Users;
public sealed record RegisterUserRequest(string DisplayName,string Email,string Password,string? PhoneNumber=null);