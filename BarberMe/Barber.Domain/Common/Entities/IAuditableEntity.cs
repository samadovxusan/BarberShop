namespace Barber.Domain.Common.Entities;

public interface IAuditableEntity : IEntity
{
    public DateTimeOffset CreatedTime { get; set; }

    public DateTimeOffset? ModifiedTime { get; set; }
}