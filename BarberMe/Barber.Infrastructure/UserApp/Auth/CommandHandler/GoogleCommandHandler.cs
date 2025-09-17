using Barber.Application.UserApp.Auth.Commands;
using Barber.Application.UserApp.Auth.Models.RequestModels;
using Barber.Application.UserApp.Auth.Services;
using Barber.Domain.Common.Commands;

namespace Barber.Infrastructure.UserApp.Auth.CommandHandler;

public class GoogleCommandHandler(IAuthService service) : ICommandHandler<LoginByGoogleCommand, ResponseAuth>
{
    public async Task<ResponseAuth> Handle(LoginByGoogleCommand request, CancellationToken cancellationToken)
    {
        return await service.LoginByGoogleAsync(request, default, cancellationToken);
    }
}