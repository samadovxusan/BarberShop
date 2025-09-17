namespace Barber.Application.UserApp.UserProfiles.Models.RequestModels;

public class NewProfileForView
{
    public Guid Id { get; set; }
    public string Fullname { get; set; }
    public int Age { get; set; }
    public string DistrictName { get; set; } = null!;
    public List<LocalizedTextDto> Interests { get; set; }
    public bool IsVerified { get; set; } = false;
    public bool IsDeleted { get; set; }
    public bool IsInvisible { get; set; } = false;
    public string? AvatarUrl { get; set; }
    public bool IsLiked { get; set; } = false;
    public bool IsPremium { get; set; } = false;
    public bool IsOnline { get; set; } = false;

    public DateTimeOffset? LastSeen { get; set; }

    public class LocalizedTextDto
    {
        public string Uz { get; set; } = null!;
        public string Ru { get; set; } = null!;
        public string En { get; set; } = null!;
    }
}