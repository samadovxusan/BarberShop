using Barber.Application.UserApp.Auth.Models.RequestModels;
using Barber.Domain.Common.Commands;

namespace Barber.Application.UserApp.Auth.Commands;

public class LoginByGoogleCommand : ICommand<ResponseAuth>
{
	public string GoogleId { get; set; } = null!;
	public string GoogleDisplayName { get; set; } = null!;
	public string? GooglePhotoUrl { get; set; } = null!;
	public string Email { get; set; } = null!;
	public string? DeviceToken { get; set; } = null!;
	public string? DeviceId { get; set; } = null!;
	public string PhoneNumber { get; set; } = null!;
}
