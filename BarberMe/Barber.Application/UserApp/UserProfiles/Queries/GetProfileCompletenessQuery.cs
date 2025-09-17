using Barber.Application.UserApp.UserProfiles.Models.RequestModels;
using Barber.Domain.Common.Queries;

namespace Barber.Application.UserApp.UserProfiles.Queries;

public class GetProfileCompletenessQuery:IQuery<ProfileCompletenessResult>
{
    public Guid UserProfileId { get; set; }
}