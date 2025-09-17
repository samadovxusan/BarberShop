using System.Text.Json.Serialization;
using Barber.Domain.Common.Entities;

namespace Barber.Domain.Users;

public class Clint : AuditableEntity
{
    public required string UserName { get; set; } = null!;
    public string? TelegramNickname { get; set; } = null!;
    public long? TelegramId { get; set; }
    public string Email { get; set; } = null!;
    public string? GoogleId { get; set; }
    public string? GoogleDisplayName { get; set; }
    public string? GooglePhotoUrl { get; set; }
    public UserRole Role { get; set; } = UserRole.User;
    public string PasswordHash { get; set; } = null!;
    public string? PhoneNumber { get; set; } = string.Empty;
    public virtual UserProfile UserProfile { get; set; } = null!;

    [JsonIgnore] public ICollection<UserDevice> UserDevices { get; set; } = new List<UserDevice>();
}