using Barber.Domain.Common.Entities;

namespace Barber.Domain.Users;

public class UserDevice : AuditableEntity
{
    public required string DeviceId { get; set; } = string.Empty;
    public string DeviceToken { get; set; } = string.Empty;
    public Guid ClintId { get; set; }
    public UserRole Role { get; set; }
    public Clint Clint { get; set; } = null!;
}