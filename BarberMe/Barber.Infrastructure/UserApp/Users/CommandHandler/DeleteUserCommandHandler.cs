using Barber.Application.UserApp.Users.Commands;
using Barber.Application.UserApp.Users.Services;
using Barber.Domain.Common.Commands;

namespace Barber.Infrastructure.UserApp.Users.CommandHandler;

public class DeleteUserCommandHandler(IUserService service) : ICommandHandler<DeleteUserCommand, bool>
{
    public async Task<bool> Handle(DeleteUserCommand request, CancellationToken cancellationToken)
    {
        var result = await service.DeleteById(request.Id, cancellationToken: cancellationToken);
        return true;
    }
}