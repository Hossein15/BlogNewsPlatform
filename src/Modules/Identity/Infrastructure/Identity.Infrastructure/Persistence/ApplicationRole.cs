using Microsoft.AspNetCore.Identity;

namespace Identity.Infrastructure.Persistence;

public sealed class ApplicationRole : IdentityRole<Guid>
{
    public string? Description { get; set; }
    public bool IsSystemRole { get; set; }
}
