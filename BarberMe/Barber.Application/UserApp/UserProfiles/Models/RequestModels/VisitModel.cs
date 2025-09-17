namespace Barber.Application.UserApp.UserProfiles.Models.RequestModels;

public class VisitModel
{
    public Guid VisitorUserId { get; set; }
    public Guid VisitedUserId { get; set; }
}