using System.ComponentModel.DataAnnotations;
using Barber.Domain.Common.Commands;

namespace Barber.Application.UserApp.Auth.Commands;

public class SendEmailMessageCommand : ICommand<bool>
{
	[EmailAddress]
	public required string Email { get; set; }
}
