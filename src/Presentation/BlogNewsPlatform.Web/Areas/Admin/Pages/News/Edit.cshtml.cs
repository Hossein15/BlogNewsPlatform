using System.ComponentModel.DataAnnotations;
using Authors.Application.Contracts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using News.Application.Contracts;
using News.Application.Contracts.Articles;
using Taxonomy.Application.Contracts;

namespace BlogNewsPlatform.Web.Areas.Admin.Pages.News;

[Authorize(Policy = "Permission:News.Edit")]
public sealed class EditModel(
    INewsApplicationService newsApplicationService,
    IAuthorsApplicationService authorsApplicationService,
    ITaxonomyApplicationService taxonomyApplicationService) : PageModel
{
    [BindProperty(SupportsGet = true)] public Guid Id { get; set; }
    [BindProperty] public InputModel Input { get; set; } = new();
    public IReadOnlyCollection<SelectListItem> Authors { get; private set; } = [];
    public IReadOnlyCollection<SelectListItem> Categories { get; private set; } = [];
    public IReadOnlyCollection<SelectListItem> Tags { get; private set; } = [];

    public async Task<IActionResult> OnGetAsync(CancellationToken cancellationToken)
    {
        var article = await newsApplicationService.GetByIdAsync(Id, cancellationToken);
        if (article is null) return NotFound();

        Input = new InputModel
        {
            Title = article.Title,
            Slug = article.Slug,
            Summary = article.Summary,
            Body = article.Body,
            AuthorId = article.AuthorId,
            CategoryId = article.CategoryId,
            TagIds = article.TagIds.ToList(),
            FeaturedImagePath = article.FeaturedImagePath,
            MetaTitle = article.MetaTitle,
            MetaDescription = article.MetaDescription
        };
        await LoadSelectionsAsync(cancellationToken);
        return Page();
    }

    public async Task<IActionResult> OnPostAsync(CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            await LoadSelectionsAsync(cancellationToken);
            return Page();
        }

        var result = await newsApplicationService.UpdateAsync(
            Id,
            new UpdateNewsRequest(
                Input.Title, Input.Summary, Input.Body,
                Input.AuthorId!.Value, Input.CategoryId!.Value,
                Input.Slug, Input.TagIds, Input.FeaturedImagePath,
                Input.MetaTitle, Input.MetaDescription),
            cancellationToken);

        if (!result.Succeeded)
        {
            foreach (var error in result.Errors) ModelState.AddModelError(string.Empty, error);
            await LoadSelectionsAsync(cancellationToken);
            return Page();
        }

        return RedirectToPage("./Index");
    }

    private async Task LoadSelectionsAsync(CancellationToken cancellationToken)
    {
        Authors = (await authorsApplicationService.GetActiveAuthorsAsync(cancellationToken))
            .Select(author => new SelectListItem(author.DisplayName, author.Id.ToString())).ToArray();
        Categories = (await taxonomyApplicationService.GetActiveCategoriesAsync(cancellationToken))
            .Select(category => new SelectListItem(category.Name, category.Id.ToString())).ToArray();
        Tags = (await taxonomyApplicationService.GetActiveTagsAsync(cancellationToken))
            .Select(tag => new SelectListItem(tag.Name, tag.Id.ToString())).ToArray();
    }

    public sealed class InputModel
    {
        [Required, StringLength(240, MinimumLength = 3)] public string Title { get; set; } = string.Empty;
        [Required, StringLength(1000, MinimumLength = 10)] public string Summary { get; set; } = string.Empty;
        [Required, MinLength(20)] public string Body { get; set; } = string.Empty;
        [Required] public Guid? AuthorId { get; set; }
        [Required] public Guid? CategoryId { get; set; }
        [StringLength(260)] public string? Slug { get; set; }
        public List<Guid> TagIds { get; set; } = [];
        [StringLength(1024)] public string? FeaturedImagePath { get; set; }
        [StringLength(160)] public string? MetaTitle { get; set; }
        [StringLength(320)] public string? MetaDescription { get; set; }
    }
}
