using Framework.Application.Contracts;
using News.Application.Contracts.Articles;

namespace News.Application.Contracts;

public interface INewsApplicationService : IApplicationService
{
    Task<NewsDto?> GetByIdAsync(Guid articleId, CancellationToken cancellationToken = default);
    Task<NewsDto?> GetPublishedBySlugAsync(string slug, CancellationToken cancellationToken = default);
    Task<PagedResult<NewsDto>> GetPagedAsync(NewsListQuery query, bool includeUnpublished = false, CancellationToken cancellationToken = default);
    Task<OperationResult<NewsDto>> CreateAsync(CreateNewsRequest request, CancellationToken cancellationToken = default);
    Task<OperationResult<NewsDto>> UpdateAsync(Guid articleId, UpdateNewsRequest request, CancellationToken cancellationToken = default);
    Task<OperationResult> PublishAsync(Guid articleId, CancellationToken cancellationToken = default);
    Task<OperationResult> ScheduleAsync(Guid articleId, DateTimeOffset scheduledForUtc, CancellationToken cancellationToken = default);
    Task<OperationResult> ArchiveAsync(Guid articleId, CancellationToken cancellationToken = default);
    Task<OperationResult> DeleteAsync(Guid articleId, CancellationToken cancellationToken = default);
    Task<int> PublishScheduledAsync(CancellationToken cancellationToken = default);
}
