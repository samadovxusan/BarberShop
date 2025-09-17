namespace Barber.Application.UserApp.Users.Models.RequestModels;

public class CreateUser
{
    public string UserName { get; set; } = string.Empty;

    public string TelegramNickname { get; set; } = string.Empty;
    public string? DeviceToken { get; set; } = string.Empty;
    public Guid? DeviceId { get; set; }
    public long? TelegramId { get; set; } = null;

    public string Email { get; set; } = string.Empty;

    public string PasswordHash { get; set; } = string.Empty;

    public string? PhoneNumber { get; set; } = string.Empty;

    public bool IsVerified { get; set; } = false;
}