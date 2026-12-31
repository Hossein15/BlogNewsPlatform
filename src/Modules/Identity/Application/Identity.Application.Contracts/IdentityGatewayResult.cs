namespace Identity.Application.Contracts;

public sealed record IdentityGatewayResult<T>(
    bool Succeeded,
    T? Value,
    IReadOnlyList<string> Errors)
{
    public static IdentityGatewayResult<T> Success(T value) => new(true, value, []);
    public static IdentityGatewayResult<T> Failure(params string[] errors) => new(false, default, errors);
}

public sealed record IdentityGatewayUser(
    Guid Id,
    string DisplayName,
    string Email,
    string? PhoneNumber,
    bool EmailConfirmed,
    bool PhoneNumberConfirmed,
    bool IsActive,
    bool IsAdministrator,
    DateTimeOffset CreatedOnUtc,
    string SecurityStamp);
