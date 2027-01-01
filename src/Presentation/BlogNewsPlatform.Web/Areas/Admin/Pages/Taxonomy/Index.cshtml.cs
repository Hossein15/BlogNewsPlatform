using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Taxonomy.Application.Contracts;
using Taxonomy.Application.Contracts.Categories;
using Taxonomy.Application.Contracts.Tags;

namespace BlogNewsPlatform.Web.Areas.Admin.Pages.Taxonomy;

[Authorize(Policy = "Permission:Taxonomy.View")]
public sealed class IndexModel(ITaxonomyApplicationService taxonomyApplicationService, IAuthorizationService authorizationService) : PageModel
{
    [BindProperty] public CategoryInputModel CategoryInput { get; set; } = new();
    [BindProperty] public TagInputModel TagInput { get; set; } = new();
    public IReadOnlyCollection<CategoryDto> Categories { get; private set; } = [];
    public IReadOnlyCollection<TagDto> Tags { get; private set; } = [];

    public async Task OnGetAsync(CancellationToken cancellationToken) =>
        await LoadTaxonomyAsync(cancellationToken);

    public async Task<IActionResult> OnPostCreateCategoryAsync(CancellationToken cancellationToken)
    {
        if (!(await authorizationService.AuthorizeAsync(User, null, "Permission:Taxonomy.Manage")).Succeeded) return Forbid();
        if (!TryValidateModel(CategoryInput, nameof(CategoryInput)))
        {
            await LoadTaxonomyAsync(cancellationToken);
            return Page();
        }

        var result = await taxonomyApplicationService.CreateCategoryAsync(
            new CreateCategoryRequest(CategoryInput.Name, CategoryInput.Slug, CategoryInput.Description),
            cancellationToken);

        if (!result.Succeeded)
        {
            foreach (var error in result.Errors) ModelState.AddModelError(string.Empty, error);
            await LoadTaxonomyAsync(cancellationToken);
            return Page();
        }

        return RedirectToPage();
    }

    public async Task<IActionResult> OnPostCreateTagAsync(CancellationToken cancellationToken)
    {
        if (!(await authorizationService.AuthorizeAsync(User, null, "Permission:Taxonomy.Manage")).Succeeded) return Forbid();
        if (!TryValidateModel(TagInput, nameof(TagInput)))
        {
            await LoadTaxonomyAsync(cancellationToken);
            return Page();
        }

        var result = await taxonomyApplicationService.CreateTagAsync(
            new CreateTagRequest(TagInput.Name, TagInput.Slug),
            cancellationToken);

        if (!result.Succeeded)
        {
            foreach (var error in result.Errors) ModelState.AddModelError(string.Empty, error);
            await LoadTaxonomyAsync(cancellationToken);
            return Page();
        }

        return RedirectToPage();
    }

    private async Task LoadTaxonomyAsync(CancellationToken cancellationToken)
    {
        Categories = await taxonomyApplicationService.GetActiveCategoriesAsync(cancellationToken);
        Tags = await taxonomyApplicationService.GetActiveTagsAsync(cancellationToken);
    }

    public sealed class CategoryInputModel
    {
        [Required, StringLength(160, MinimumLength = 2)] public string Name { get; set; } = string.Empty;
        [StringLength(180)] public string? Slug { get; set; }
        [StringLength(1000)] public string? Description { get; set; }
    }

    public sealed class TagInputModel
    {
        [Required, StringLength(100, MinimumLength = 2)] public string Name { get; set; } = string.Empty;
        [StringLength(120)] public string? Slug { get; set; }
    }
}
