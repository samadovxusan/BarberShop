using Barber.Domain.Common.Commands;

namespace Barber.Application.UserApp.Auth.Commands;

public class LogOutCommand : ICommand<bool>
{
    public string DeviceId { get; set; } = null!;
}