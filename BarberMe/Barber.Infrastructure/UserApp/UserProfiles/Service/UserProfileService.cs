using System.Linq.Expressions;
using AutoMapper;
using Barber.Application.UserApp.UserProfiles.Models.RequestModels;
using Barber.Application.UserApp.UserProfiles.Service;
using Barber.Domain.Common.Commands;
using Barber.Domain.Common.Queries;
using Barber.Domain.Users;
using Barber.Infrastructure.Common;
using Barber.Infrastructure.Exceptions;
using Barber.Infrastructure.Helpers;
using Barber.Infrastructure.UserApp.UserProfiles.Mappers;
using Barber.Persistence.Caching.Brokers;
using Barber.Persistence.Extensions;
using Barber.Persistence.Repositories.Interface;
using Microsoft.Extensions.Logging;

namespace Barber.Infrastructure.UserApp.UserProfiles.Service;

public class UserProfileService(IUserProfileRepository repository, IMapper mapper)
    : IUserProfileService
{
    public IQueryable<UserProfile> Get(Expression<Func<UserProfile, bool>>? predicate = default,
        QueryOptions queryOptions = default)
        => repository.Get(predicate, queryOptions);

    public IQueryable<UserProfile> Get(UserProfileFilter userProfileFilter, QueryOptions queryOptions = default)
        => repository.Get(queryOptions: queryOptions).ApplyPagination(userProfileFilter);

    public ValueTask<ProfileCompletenessResult> GetProfileCompleteness(Guid id, QueryOptions queryOptions = default)
    {
        throw new NotImplementedException();
    }

    public ValueTask<UserProfile> GetUserInteresting(Guid userProfileId, QueryOptions queryOptions = default)
    {
        throw new NotImplementedException();
    }

    public ValueTask<UserProfile?> GetByIdAsync(Guid userprofileId, QueryOptions queryOptions = default)
        => repository.GetByIdAsync(userprofileId, queryOptions);

    public ValueTask<bool?> GetUserProfileSubscriptionAsync(Guid userprofileId, QueryOptions queryOptions = default,
        CancellationToken cancellationToken = default)
    {
        throw new NotImplementedException();
    }

    public async ValueTask<UserProfile> CreateAsync(CreateUserProfile user, CommandOptions commandOptions = default,
        CancellationToken cancellationToken = default)
    {
        var userId = HttpContextHelper.UserId;
        var userProfile = mapper.Map<UserProfile>(user);
        userProfile.ClintId = userId.Value;
        var result = await repository.CreateAsync(userProfile, commandOptions, cancellationToken);
        return result;
    }

    public ValueTask<UserProfile> UpdateAsync(UpdateUserProfile user, CommandOptions commandOptions = default,
        CancellationToken cancellationToken = default)
    {
        var userProfile = mapper.Map<UserProfile>(user);
        return repository.UpdateAsync(userProfile, commandOptions, cancellationToken);
    }

    public ValueTask<UserProfile?> DeleteByIdAsync(Guid userprofileId, CommandOptions commandOptions = default,
        CancellationToken cancellationToken = default)
        => repository.DeleteByIdAsync(userprofileId, commandOptions, cancellationToken);

    public ValueTask LogVisitAsync(VisitModel visit, CancellationToken cancellationToken = default)
    {
        throw new NotImplementedException();
    }

    public ValueTask<List<NewProfileForView>> GetVisitsAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        throw new NotImplementedException();
    }
}