using Framework.Domain;

namespace Taxonomy.Domain.Tags;

public sealed class Tag : AggregateRoot, IAuditableEntity
{
    private Tag() { }

    private Tag(string name, string slug)
    {
        Name = name;
        Slug = slug;
        IsActive = true;
        CreatedOnUtc = DateTimeOffset.UtcNow;
    }

    public string Name { get; private set; } = string.Empty;
    public string Slug { get; private set; } = string.Empty;
    public bool IsActive { get; private set; }
    public DateTimeOffset CreatedOnUtc { get; set; }
    public DateTimeOffset? ModifiedOnUtc { get; set; }

    public static Tag Create(string name, string slug)
    {
        if (string.IsNullOrWhiteSpace(name)) throw new DomainException("Tag name is required.");
        if (string.IsNullOrWhiteSpace(slug)) throw new DomainException("Tag slug is required.");
        return new Tag(name.Trim(), slug.Trim());
    }

    public void Update(string name, string slug)
    {
        if (string.IsNullOrWhiteSpace(name)) throw new DomainException("Tag name is required.");
        if (string.IsNullOrWhiteSpace(slug)) throw new DomainException("Tag slug is required.");
        Name = name.Trim();
        Slug = slug.Trim();
    }

    public void Deactivate() => IsActive = false;
    public void Activate() => IsActive = true;
}
