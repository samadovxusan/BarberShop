namespace Barber.Application.UserApp.Auth.Models.RequestModels;

public class ResponseAuth
{
    public string Token { get; set; } = null!;
    public bool HasProfile { get; set; } 
}