using Barber.Domain.Common.Queries;

namespace Barber.Application.UserApp.UserProfiles.Queries;

public class GetUserProfileSubscriptionQuery:IQuery<bool?>
{
    public Guid UserprofileId { get; set; }
}