using Barber.Domain.Enums;

namespace Barber.Application.UserApp.UserProfiles.Models.RequestModels;

public class UpdateUserProfile
{
    public required string Fullname { get; set; }
    public DateTime DateOfBirth { get; set; }
    public string? Languages { get; set; } = "ru";
    public Guid? ReferralId { get; set; }
    public bool IsOnline { get; set; }
    public Role Role { get; set; }
    public DateTimeOffset? LastSeen { get; set; }
}