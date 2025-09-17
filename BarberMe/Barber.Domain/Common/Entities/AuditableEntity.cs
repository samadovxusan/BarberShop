
namespace Barber.Domain.Common.Entities;

public abstract class AuditableEntity : Entity, IAuditableEntity
{
    public DateTimeOffset CreatedTime { get; set; } = DateTimeOffset.UtcNow;

    public DateTimeOffset? ModifiedTime { get; set; }
}