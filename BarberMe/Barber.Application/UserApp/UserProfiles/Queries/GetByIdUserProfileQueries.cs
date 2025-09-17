using Barber.Domain.Common.Queries;
using Barber.Domain.Users;

namespace Barber.Application.UserApp.UserProfiles.Queries;

public abstract class GetByIdUserProfileQueries : IQuery<UserProfile>
{
    public Guid UserProfileId { get; set; }
}