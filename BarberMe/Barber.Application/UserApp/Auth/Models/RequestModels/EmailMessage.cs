using System.ComponentModel.DataAnnotations;

namespace Barber.Application.UserApp.Auth.Models.RequestModels;

public class EmailMessage
{
	[Required]
	public string To { get; set; } = string.Empty;

	[Required]
	public string Subject { get; set; } = string.Empty;

	[Required]
	public string Body { get; set; }
}