namespace Barber.Application.UserApp.UserProfiles.Models.RequestModels;

public class UpdateUserInvisibleModel
{
    public Guid VisitorUserId { get; set; }
    public bool Invisible { get; set; }
}