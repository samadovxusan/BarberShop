using Barber.Domain.Common.Commands;

namespace Barber.Application.UserApp.Users.Commands;

public class DeleteUserCommand:ICommand<bool>
{
    public Guid Id { get; set; }
}