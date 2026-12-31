using Framework.Domain;

namespace Taxonomy.Domain.Categories;

public sealed class Category : AggregateRoot, IAuditableEntity
{
    private Category() { }

    private Category(string name, string slug, string? description, Guid? parentCategoryId)
    {
        Name = name;
        Slug = slug;
        Description = description;
        ParentCategoryId = parentCategoryId;
        IsActive = true;
        CreatedOnUtc = DateTimeOffset.UtcNow;
    }

    public string Name { get; private set; } = string.Empty;
    public string Slug { get; private set; } = string.Empty;
    public string? Description { get; private set; }
    public Guid? ParentCategoryId { get; private set; }
    public bool IsActive { get; private set; }
    public DateTimeOffset CreatedOnUtc { get; set; }
    public DateTimeOffset? ModifiedOnUtc { get; set; }

    public static Category Create(string name, string slug, string? description, Guid? parentCategoryId)
    {
        if (string.IsNullOrWhiteSpace(name)) throw new DomainException("Category name is required.");
        if (string.IsNullOrWhiteSpace(slug)) throw new DomainException("Category slug is required.");
        return new Category(name.Trim(), slug.Trim(), Normalize(description), parentCategoryId);
    }

    public void Update(string name, string slug, string? description, Guid? parentCategoryId)
    {
        if (string.IsNullOrWhiteSpace(name)) throw new DomainException("Category name is required.");
        if (string.IsNullOrWhiteSpace(slug)) throw new DomainException("Category slug is required.");
        if (parentCategoryId == Id) throw new DomainException("A category cannot be its own parent.");
        Name = name.Trim();
        Slug = slug.Trim();
        Description = Normalize(description);
        ParentCategoryId = parentCategoryId;
    }

    public void Deactivate() => IsActive = false;
    public void Activate() => IsActive = true;

    private static string? Normalize(string? value) =>
        string.IsNullOrWhiteSpace(value) ? null : value.Trim();
}
