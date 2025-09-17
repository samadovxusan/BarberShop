using Barber.Application.UserApp.UserProfiles.Models.RequestModels;
using Barber.Application.UserApp.UserProfiles.Queries;
using Barber.Application.UserApp.UserProfiles.Service;
using Barber.Domain.Common.Queries;

namespace Barber.Infrastructure.UserApp.UserProfiles.QueryHandler;

public class GetProfileCompletenessQueryHandler(IUserProfileService service)
    : IQueryHandler<GetProfileCompletenessQuery, ProfileCompletenessResult>
{
    public async Task<ProfileCompletenessResult> Handle(GetProfileCompletenessQuery request,
        CancellationToken cancellationToken)
    {
        return await service.GetProfileCompleteness(request.UserProfileId);
    }
}