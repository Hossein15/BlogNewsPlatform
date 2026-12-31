using Identity.Infrastructure.Security;
using Xunit;

namespace Identity.Application.Tests;

public sealed class PasswordHashingServiceTests
{
    private readonly PasswordHashingService _passwordHashingService = new();

    [Fact]
    public void Hash_ShouldCreateDifferentHashesForSamePassword()
    {
        var firstHash = _passwordHashingService.Hash("StrongPassword123");
        var secondHash = _passwordHashingService.Hash("StrongPassword123");

        Assert.NotEqual(firstHash, secondHash);
    }

    [Fact]
    public void Verify_ShouldAcceptCorrectPassword()
    {
        const string password = "StrongPassword123";
        var passwordHash = _passwordHashingService.Hash(password);

        Assert.True(_passwordHashingService.Verify(password, passwordHash));
    }

    [Fact]
    public void Verify_ShouldRejectIncorrectPassword()
    {
        var passwordHash = _passwordHashingService.Hash("StrongPassword123");

        Assert.False(_passwordHashingService.Verify("IncorrectPassword123", passwordHash));
    }
}
