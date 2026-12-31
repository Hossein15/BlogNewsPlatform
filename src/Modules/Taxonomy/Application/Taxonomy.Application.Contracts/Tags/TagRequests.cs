namespace Taxonomy.Application.Contracts.Tags;

public sealed record CreateTagRequest(string Name, string? Slug = null);
public sealed record UpdateTagRequest(string Name, string? Slug = null, bool IsActive = true);
