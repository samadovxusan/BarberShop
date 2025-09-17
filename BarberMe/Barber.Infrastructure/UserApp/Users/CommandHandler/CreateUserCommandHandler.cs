using Barber.Application.UserApp.Users.Commands;
using Barber.Application.UserApp.Users.Services;
using Barber.Domain.Common.Commands;

namespace Barber.Infrastructure.UserApp.Users.CommandHandler;

public class CreateUserCommandHandler(IUserService service) : ICommandHandler<CreateUserCommand, bool>
{
    public async Task<bool> Handle(CreateUserCommand request, CancellationToken cancellationToken)
    {
        var result = await service.CreateAsync(request.User, cancellationToken: cancellationToken);
        return true;
    }
}