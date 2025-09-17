using Barber.Domain.Users;

namespace Barber.Application.UserApp.Users.Models.RequestModels;

public class UpdateUser
{
    public string UserName { get; set; } = string.Empty;

    public string TelegramNickname { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;
    public UserRole Role { get; set; } = UserRole.User;
    public string DeviceToken { get; set; } = string.Empty;
    public string DeviceId { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;

    public string PhoneNumber { get; set; } = string.Empty;
    public bool IsVerified { get; set; } = false;
}