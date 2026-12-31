namespace Framework.Domain;

public interface IAuditableEntity
{
    DateTimeOffset CreatedOnUtc { get; set; }
    DateTimeOffset? ModifiedOnUtc { get; set; }
}
