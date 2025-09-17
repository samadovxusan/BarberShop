using Barber.Domain.Common.Commands;

namespace Barber.Application.UserApp.Auth.Commands;

public class UpdateDeviceCommand : ICommand<bool>
{
	public string DeviceId { get; set; } = null!;
	public string DeviceToken { get; set; } = null!;
}
