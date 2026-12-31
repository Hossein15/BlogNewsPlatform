using Framework.Application.Contracts;
using Framework.Domain;
using Microsoft.EntityFrameworkCore;

namespace Framework.Infrastructure;

public abstract class RepositoryBase<TAggregate>(DbContext dbContext) : IRepositoryBase<TAggregate>
    where TAggregate : AggregateRoot
{
    protected DbContext DbContext { get; } = dbContext ?? throw new ArgumentNullException(nameof(dbContext));

    protected DbSet<TAggregate> Set => DbContext.Set<TAggregate>();

    public virtual Task<TAggregate?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
        Set.FirstOrDefaultAsync(aggregate => aggregate.Id == id, cancellationToken);

    public virtual Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken = default) =>
        Set.AnyAsync(aggregate => aggregate.Id == id, cancellationToken);

    public virtual Task AddAsync(TAggregate aggregate, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(aggregate);
        return Set.AddAsync(aggregate, cancellationToken).AsTask();
    }

    public virtual void Update(TAggregate aggregate)
    {
        ArgumentNullException.ThrowIfNull(aggregate);
        Set.Update(aggregate);
    }

    public virtual void Remove(TAggregate aggregate)
    {
        ArgumentNullException.ThrowIfNull(aggregate);
        Set.Remove(aggregate);
    }
}
