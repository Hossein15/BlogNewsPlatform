namespace Identity.Application.Contracts.Users;

public sealed record UserDto(
    Guid Id,
    string DisplayName,
    string Email,
    string? PhoneNumber,
    bool EmailConfirmed,
    bool PhoneNumberConfirmed,
    bool IsActive,
    bool IsAdministrator,
    DateTimeOffset CreatedOnUtc);
