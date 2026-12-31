namespace Taxonomy.Application.Contracts.Tags;

public sealed record TagDto(Guid Id, string Name, string Slug, bool IsActive);
