using Barber.Application.UserApp.Users.Models.RequestModels;
using Barber.Domain.Common.Commands;

namespace Barber.Application.UserApp.Users.Commands;

public class CreateUserCommand:ICommand<bool>
{
    public CreateUser User { get; set; } = null!;
}