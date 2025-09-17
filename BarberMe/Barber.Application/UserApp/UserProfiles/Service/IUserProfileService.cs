using System.Linq.Expressions;
using Barber.Application.UserApp.UserProfiles.Models.RequestModels;
using Barber.Domain.Common.Commands;
using Barber.Domain.Common.Queries;
using Barber.Domain.Users;

namespace Barber.Application.UserApp.UserProfiles.Service;

public interface IUserProfileService
{
    IQueryable<UserProfile> Get(
        Expression<Func<UserProfile, bool>>? predicate = default,
        QueryOptions queryOptions = default);

    IQueryable<UserProfile> Get(UserProfileFilter userProfileFilter,
        QueryOptions queryOptions = default);


    ValueTask<ProfileCompletenessResult> GetProfileCompleteness(Guid id,
        QueryOptions queryOptions = default);

    ValueTask<UserProfile> GetUserInteresting(Guid userProfileId,
        QueryOptions queryOptions = default);

    ValueTask<UserProfile?> GetByIdAsync(Guid userprofileId,
        QueryOptions queryOptions = default
    );

    ValueTask<bool?> GetUserProfileSubscriptionAsync(Guid userprofileId, QueryOptions queryOptions = default,
        CancellationToken cancellationToken = default);


    ValueTask<UserProfile> CreateAsync(CreateUserProfile user,
        CommandOptions commandOptions = default,
        CancellationToken cancellationToken = default);

    ValueTask<UserProfile> UpdateAsync(UpdateUserProfile user,
        CommandOptions commandOptions = default,
        CancellationToken cancellationToken = default);

    ValueTask<UserProfile?> DeleteByIdAsync(Guid userprofileId,
        CommandOptions commandOptions = default,
        CancellationToken cancellationToken = default);

    ValueTask LogVisitAsync(VisitModel visit, CancellationToken cancellationToken = default);
    ValueTask<List<NewProfileForView>> GetVisitsAsync(Guid userId, CancellationToken cancellationToken = default);
}