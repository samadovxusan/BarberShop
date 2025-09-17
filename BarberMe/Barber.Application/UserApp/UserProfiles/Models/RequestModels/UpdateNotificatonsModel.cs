namespace Barber.Application.UserApp.UserProfiles.Models.RequestModels;

public class UpdateNotificatonsModel
{ 
    public Guid UserId { get; set; }
    public Guid NotificationTypeId { get; set; }
    public bool Enabled { get; set; }
}