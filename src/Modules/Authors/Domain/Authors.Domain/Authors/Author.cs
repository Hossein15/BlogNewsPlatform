using Framework.Domain;

namespace Authors.Domain.Authors;

public sealed class Author : AggregateRoot, IAuditableEntity
{
    private Author() { }

    private Author(string displayName, string slug, string? biography, string? avatarUrl)
    {
        DisplayName = displayName;
        Slug = slug;
        Biography = biography;
        AvatarUrl = avatarUrl;
        IsActive = true;
        CreatedOnUtc = DateTimeOffset.UtcNow;
    }

    public string DisplayName { get; private set; } = string.Empty;
    public string Slug { get; private set; } = string.Empty;
    public string? Biography { get; private set; }
    public string? AvatarUrl { get; private set; }
    public bool IsActive { get; private set; }
    public DateTimeOffset CreatedOnUtc { get; set; }
    public DateTimeOffset? ModifiedOnUtc { get; set; }

    public static Author Create(string displayName, string slug, string? biography, string? avatarUrl)
    {
        if (string.IsNullOrWhiteSpace(displayName)) throw new DomainException("Author name is required.");
        if (string.IsNullOrWhiteSpace(slug)) throw new DomainException("Author slug is required.");
        return new Author(displayName.Trim(), slug.Trim(), Normalize(biography), Normalize(avatarUrl));
    }

    public void Update(string displayName, string slug, string? biography, string? avatarUrl)
    {
        if (string.IsNullOrWhiteSpace(displayName)) throw new DomainException("Author name is required.");
        if (string.IsNullOrWhiteSpace(slug)) throw new DomainException("Author slug is required.");
        DisplayName = displayName.Trim();
        Slug = slug.Trim();
        Biography = Normalize(biography);
        AvatarUrl = Normalize(avatarUrl);
    }

    public void Deactivate() => IsActive = false;
    public void Activate() => IsActive = true;

    private static string? Normalize(string? value) =>
        string.IsNullOrWhiteSpace(value) ? null : value.Trim();
}
