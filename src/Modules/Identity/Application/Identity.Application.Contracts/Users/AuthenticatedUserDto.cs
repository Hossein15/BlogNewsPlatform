namespace Identity.Application.Contracts.Users;

public sealed record AuthenticatedUserDto(UserDto User, string SecurityStamp);
