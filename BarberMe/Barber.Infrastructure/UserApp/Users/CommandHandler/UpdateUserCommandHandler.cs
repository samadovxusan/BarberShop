using Barber.Application.UserApp.Users.Commands;
using Barber.Application.UserApp.Users.Services;
using Barber.Domain.Common.Commands;

namespace Barber.Infrastructure.UserApp.Users.CommandHandler;

public class UpdateUserCommandHandler(IUserService service) : ICommandHandler<UpdateUserCommand, bool>
{
    public async Task<bool> Handle(UpdateUserCommand request, CancellationToken cancellationToken)
    {
        var result = await service.UpdateAsync(request.User, cancellationToken: cancellationToken);
        return true;
    }
}