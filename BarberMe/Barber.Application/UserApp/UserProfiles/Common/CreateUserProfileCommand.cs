using Barber.Application.UserApp.UserProfiles.Models.RequestModels;
using Barber.Domain.Common.Commands;

namespace Barber.Application.UserApp.UserProfiles.Common;

public class CreateUserProfileCommand : ICommand<bool>
{
    public CreateUserProfile CreateUserProfile { get; set; } = null!;
}