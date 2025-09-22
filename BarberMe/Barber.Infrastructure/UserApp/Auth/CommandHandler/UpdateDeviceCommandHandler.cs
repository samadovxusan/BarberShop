using Barber.Application.UserApp.Auth.Commands;
using Barber.Application.UserApp.Auth.Services;
using Barber.Domain.Common.Commands;

namespace Barber.Infrastructure.UserApp.Auth.CommandHandler;

public class UpdateDeviceCommandHandler(IAuthService authService) : ICommandHandler<UpdateDeviceCommand, bool>
{
    public async Task<bool> Handle(UpdateDeviceCommand request, CancellationToken cancellationToken)
    {
        var result =
            await authService.UpdateDeviceToken(request.DeviceId, request.DeviceToken, default, cancellationToken);
        return result;
    }
}