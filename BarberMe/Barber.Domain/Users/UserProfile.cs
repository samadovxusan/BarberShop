using Barber.Domain.Common.Entities;
using Barber.Domain.Enums;
using Barber.Domain.Imagies;

namespace Barber.Domain.Users;

public class UserProfile : AuditableEntity
{
    public required string Fullname { get; set; }
    public DateTime DateOfBirth { get; set; }
    public string? Languages { get; set; } = "ru";
    public Guid? ReferralId { get; set; }
    public bool IsOnline { get; set; }
    public Role Role { get; set; }
    public DateTimeOffset? LastSeen { get; set; }
    public ICollection<Images> Images { get; set; }
    public required Guid ClintId { get; set; }
    public virtual Clint Clint { get; set; } = null!;
}