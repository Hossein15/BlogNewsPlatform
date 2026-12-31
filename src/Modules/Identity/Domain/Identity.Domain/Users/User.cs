using Framework.Domain;

namespace Identity.Domain.Users;

public sealed class User : AggregateRoot, IAuditableEntity
{
    private User()
    {
    }

    private User(string displayName, string email, string passwordHash, string? phoneNumber)
    {
        DisplayName = displayName;
        Email = email;
        NormalizedEmail = email.Trim().ToUpperInvariant();
        PasswordHash = passwordHash;
        PhoneNumber = phoneNumber;
        SecurityStamp = Guid.NewGuid().ToString("N");
        IsActive = true;
        CreatedOnUtc = DateTimeOffset.UtcNow;
    }

    public string DisplayName { get; private set; } = string.Empty;
    public string Email { get; private set; } = string.Empty;
    public string NormalizedEmail { get; private set; } = string.Empty;
    public string PasswordHash { get; private set; } = string.Empty;
    public string SecurityStamp { get; private set; } = string.Empty;
    public string? PhoneNumber { get; private set; }
    public bool EmailConfirmed { get; private set; }
    public bool PhoneNumberConfirmed { get; private set; }
    public bool IsActive { get; private set; }
    public bool IsAdministrator { get; private set; }
    public DateTimeOffset CreatedOnUtc { get; set; }
    public DateTimeOffset? ModifiedOnUtc { get; set; }

    public static User Create(
        string displayName,
        string email,
        string passwordHash,
        string? phoneNumber = null)
    {
        if (string.IsNullOrWhiteSpace(displayName))
            throw new DomainException("Display name is required.");

        if (string.IsNullOrWhiteSpace(email) || !email.Contains('@', StringComparison.Ordinal))
            throw new DomainException("A valid email address is required.");

        if (string.IsNullOrWhiteSpace(passwordHash))
            throw new DomainException("A password hash is required.");

        return new User(
            displayName.Trim(),
            email.Trim(),
            passwordHash,
            string.IsNullOrWhiteSpace(phoneNumber) ? null : phoneNumber.Trim());
    }

    public void UpdateProfile(string displayName, string? phoneNumber)
    {
        if (string.IsNullOrWhiteSpace(displayName))
            throw new DomainException("Display name is required.");

        DisplayName = displayName.Trim();
        PhoneNumber = string.IsNullOrWhiteSpace(phoneNumber) ? null : phoneNumber.Trim();
    }

    public void ConfirmEmail() => EmailConfirmed = true;

    public void ConfirmPhoneNumber() => PhoneNumberConfirmed = true;

    public void Deactivate()
    {
        IsActive = false;
        RefreshSecurityStamp();
    }

    public void Activate()
    {
        IsActive = true;
        RefreshSecurityStamp();
    }

    public void GrantAdministratorAccess()
    {
        IsAdministrator = true;
        RefreshSecurityStamp();
    }

    public void RevokeAdministratorAccess()
    {
        IsAdministrator = false;
        RefreshSecurityStamp();
    }

    private void RefreshSecurityStamp() => SecurityStamp = Guid.NewGuid().ToString("N");
}
