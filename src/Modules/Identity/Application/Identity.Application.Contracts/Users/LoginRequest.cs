namespace Identity.Application.Contracts.Users;

public sealed record LoginRequest(string Email, string Password);
