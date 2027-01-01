using System.ComponentModel.DataAnnotations;
using Authors.Application.Contracts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace BlogNewsPlatform.Web.Areas.Admin.Pages.Authors;

[Authorize(Policy = "Permission:Authors.View")]
public sealed class IndexModel(IAuthorsApplicationService authorsApplicationService, IAuthorizationService authorizationService) : PageModel
{
    [BindProperty] public InputModel Input { get; set; } = new();
    public IReadOnlyCollection<AuthorDto> Authors { get; private set; } = [];

    public async Task OnGetAsync(CancellationToken cancellationToken) =>
        await LoadAuthorsAsync(cancellationToken);

    public async Task<IActionResult> OnPostAsync(CancellationToken cancellationToken)
    {
        if (!(await authorizationService.AuthorizeAsync(User, null, "Permission:Authors.Manage")).Succeeded) return Forbid();
        if (!ModelState.IsValid)
        {
            await LoadAuthorsAsync(cancellationToken);
            return Page();
        }

        var result = await authorsApplicationService.CreateAuthorAsync(
            new CreateAuthorRequest(Input.DisplayName, Input.Slug, Input.Biography, Input.AvatarUrl),
            cancellationToken);

        if (!result.Succeeded)
        {
            foreach (var error in result.Errors) ModelState.AddModelError(string.Empty, error);
            await LoadAuthorsAsync(cancellationToken);
            return Page();
        }

        return RedirectToPage();
    }

    private async Task LoadAuthorsAsync(CancellationToken cancellationToken) =>
        Authors = await authorsApplicationService.GetActiveAuthorsAsync(cancellationToken);

    public sealed class InputModel
    {
        [Required, StringLength(160, MinimumLength = 2)] public string DisplayName { get; set; } = string.Empty;
        [StringLength(180)] public string? Slug { get; set; }
        [StringLength(4000)] public string? Biography { get; set; }
        [StringLength(1024)] public string? AvatarUrl { get; set; }
    }
}
