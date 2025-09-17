using AutoMapper;
using Barber.Application.UserApp.UserProfiles.Models.RequestModels;
using Barber.Application.UserApp.UserProfiles.Queries;
using Barber.Application.UserApp.UserProfiles.Service;
using Barber.Domain.Common.Queries;
using Barber.Domain.Users;
using Barber.Infrastructure.Exceptions;

namespace Barber.Infrastructure.UserApp.UserProfiles.QueryHandler;

public class GetByIdUserProfileQueriesHandler(
    IUserProfileService service
) : IQueryHandler<GetByIdUserProfileQueries, UserProfile>


{
    public async Task<UserProfile> Handle(GetByIdUserProfileQueries request, CancellationToken cancellationToken)
    {
        var result = await service.GetByIdAsync(request.UserProfileId);
        return result;
    }
}