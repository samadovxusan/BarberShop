using Barber.Application.UserApp.UserProfiles.Queries;
using Barber.Application.UserApp.UserProfiles.Service;
using Barber.Domain.Common.Queries;

namespace Barber.Infrastructure.UserApp.UserProfiles.QueryHandler;

public class GetUserProfileSubscriptionQueryHandler(IUserProfileService service)
    : IQueryHandler<GetUserProfileSubscriptionQuery, bool?>
{
    public async Task<bool?> Handle(GetUserProfileSubscriptionQuery request, CancellationToken cancellationToken)
    {
        return await service.GetUserProfileSubscriptionAsync(request.UserprofileId,
            cancellationToken: cancellationToken);
    }
}