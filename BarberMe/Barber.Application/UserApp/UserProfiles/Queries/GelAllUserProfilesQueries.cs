using Barber.Application.UserApp.UserProfiles.Models.RequestModels;
using Barber.Domain.Common.Queries;
using Barber.Domain.Users;

namespace Barber.Application.UserApp.UserProfiles.Queries;

public class GelAllUserProfilesQueries : IQuery<ICollection<UserProfile>>
{
    public UserProfileFilter FilterFields { get; set; } = new UserProfileFilter();
}