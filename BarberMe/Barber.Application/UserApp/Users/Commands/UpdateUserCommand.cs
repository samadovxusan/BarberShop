using Barber.Application.UserApp.Users.Models.RequestModels;
using Barber.Domain.Common.Commands;

namespace Barber.Application.UserApp.Users.Commands;

public class UpdateUserCommand:ICommand<bool>
{
    public UpdateUser User { get; set; } = null!;
}