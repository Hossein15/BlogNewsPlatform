namespace Taxonomy.Application.Contracts.Categories;

public sealed record CreateCategoryRequest(
    string Name,
    string? Slug = null,
    string? Description = null,
    Guid? ParentCategoryId = null);

public sealed record UpdateCategoryRequest(
    string Name,
    string? Slug = null,
    string? Description = null,
    Guid? ParentCategoryId = null,
    bool IsActive = true);
