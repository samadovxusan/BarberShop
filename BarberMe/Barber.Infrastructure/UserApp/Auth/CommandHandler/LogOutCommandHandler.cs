using Barber.Application.UserApp.Auth.Commands;
using Barber.Application.UserApp.Auth.Services;
using Barber.Domain.Common.Commands;

namespace Barber.Infrastructure.UserApp.Auth.CommandHandler;

public class LogOutCommandHandler(IAuthService service) : ICommandHandler<LogOutCommand, bool>
{
    public async Task<bool> Handle(LogOutCommand request, CancellationToken cancellationToken)
    {
        return await service.LogOutAsync(request.DeviceId, cancellationToken: cancellationToken);
    }
}