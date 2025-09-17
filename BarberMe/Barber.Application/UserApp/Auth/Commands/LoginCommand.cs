using Barber.Application.UserApp.Auth.Models.RequestModels;
using Barber.Domain.Common.Commands;

namespace Barber.Application.UserApp.Auth.Commands;

public class LoginCommand : ICommand<ResponseAuth>
{
	public Login Login { get; set; } = null!;
}
