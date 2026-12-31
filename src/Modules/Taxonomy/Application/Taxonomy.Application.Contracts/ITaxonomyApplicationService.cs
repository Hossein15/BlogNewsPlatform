using Framework.Application.Contracts;
using Taxonomy.Application.Contracts.Categories;
using Taxonomy.Application.Contracts.Tags;

namespace Taxonomy.Application.Contracts;

public interface ITaxonomyApplicationService : IApplicationService
{
    Task<CategoryDto?> GetCategoryByIdAsync(Guid categoryId, CancellationToken cancellationToken = default);
    Task<IReadOnlyCollection<CategoryDto>> GetActiveCategoriesAsync(CancellationToken cancellationToken = default);
    Task<OperationResult<CategoryDto>> CreateCategoryAsync(CreateCategoryRequest request, CancellationToken cancellationToken = default);
    Task<OperationResult<CategoryDto>> UpdateCategoryAsync(Guid categoryId, UpdateCategoryRequest request, CancellationToken cancellationToken = default);

    Task<IReadOnlyCollection<TagDto>> GetTagsByIdsAsync(IReadOnlyCollection<Guid> tagIds, CancellationToken cancellationToken = default);
    Task<IReadOnlyCollection<TagDto>> GetActiveTagsAsync(CancellationToken cancellationToken = default);
    Task<OperationResult<TagDto>> CreateTagAsync(CreateTagRequest request, CancellationToken cancellationToken = default);
    Task<OperationResult<TagDto>> UpdateTagAsync(Guid tagId, UpdateTagRequest request, CancellationToken cancellationToken = default);
}
