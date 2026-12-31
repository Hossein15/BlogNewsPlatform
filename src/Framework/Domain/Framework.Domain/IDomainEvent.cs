namespace Framework.Domain;

public interface IDomainEvent
{
    DateTimeOffset OccurredOnUtc { get; }
}
