using Barber.Application.UserApp.Auth.Commands;
using Barber.Application.UserApp.Auth.Models.RequestModels;
using Barber.Application.UserApp.Auth.Services;
using Barber.Domain.Common.Commands;

namespace Barber.Infrastructure.UserApp.Auth.CommandHandler;

public class LoginCommandHandler(IAuthService authService) : ICommandHandler<LoginCommand, ResponseAuth>
{
    public async Task<ResponseAuth> Handle(LoginCommand request, CancellationToken cancellationToken)
    {
        var result = await authService.LoginAsync(request.Login, cancellationToken: cancellationToken);
        return result;
    }
}