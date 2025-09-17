using Barber.Application.UserApp.Auth.Commands;
using Barber.Application.UserApp.Auth.Services;
using Barber.Domain.Common.Commands;

namespace Barber.Infrastructure.UserApp.Auth.CommandHandler;

public class GuestCommandHandler(IAuthService authService) : ICommandHandler<GuestCommand, string>
{
    public async Task<string> Handle(GuestCommand request, CancellationToken cancellationToken)
    {
        var result = await authService.LoginAsGuest(request.DeviceId, request.DeviceToken,
            cancellationToken: cancellationToken);
        return result;
    }
}