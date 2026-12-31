namespace Authors.Application.Contracts;

public sealed record CreateAuthorRequest(
    string DisplayName,
    string? Slug = null,
    string? Biography = null,
    string? AvatarUrl = null);

public sealed record UpdateAuthorRequest(
    string DisplayName,
    string? Slug = null,
    string? Biography = null,
    string? AvatarUrl = null,
    bool IsActive = true);
