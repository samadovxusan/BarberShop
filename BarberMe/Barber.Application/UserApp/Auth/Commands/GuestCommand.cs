using Barber.Domain.Common.Commands;

namespace Barber.Application.UserApp.Auth.Commands;

public class GuestCommand : ICommand<string>
{
	public string DeviceId { get; set; } = null!;
	public string DeviceToken { get; set; } = null!;
}