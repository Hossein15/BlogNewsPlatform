namespace Authors.Application.Contracts;

public sealed record AuthorDto(
    Guid Id,
    string DisplayName,
    string Slug,
    string? Biography,
    string? AvatarUrl,
    bool IsActive);
