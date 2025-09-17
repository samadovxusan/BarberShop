using Barber.Domain.Common.Commands;

namespace Barber.Application.UserApp.UserProfiles.Common;

public class DeleteUserProfileCommand:ICommand<bool>
{
    public Guid UserProfileId { get; set; }
}