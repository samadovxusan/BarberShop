using Barber.Application.UserApp.UserProfiles.Models.RequestModels;
using Barber.Domain.Common.Commands;

namespace Barber.Application.UserApp.UserProfiles.Common;

public class UpdateUserProfileCommand:ICommand<bool>
{
    public UpdateUserProfile UpdateUserProfile { get; set; } = null!;
}