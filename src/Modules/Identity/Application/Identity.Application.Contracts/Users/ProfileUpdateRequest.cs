namespace Identity.Application.Contracts.Users;

public sealed record ProfileUpdateRequest(string DisplayName, string? PhoneNumber);
