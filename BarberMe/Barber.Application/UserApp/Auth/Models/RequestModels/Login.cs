namespace Barber.Application.UserApp.Auth.Models.RequestModels;

public record Login
{
	public string Username { get; set; } = null!;
	public string Password { get; set; } = null!;
}
