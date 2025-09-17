using System.Linq.Expressions;
using Barber.Domain.Common.Commands;
using Barber.Domain.Common.Queries;
using Barber.Domain.Users;

namespace Barber.Persistence.Repositories.Interface;

public interface IUserProfileRepository
{
    IQueryable<UserProfile> Get(Expression<Func<UserProfile, bool>>? predicate = default,
        QueryOptions queryOptions = default);

    ValueTask<UserProfile?> GetByIdAsync(Guid clientId, QueryOptions queryOptions = default,
        CancellationToken cancellationToken = default);

    ValueTask<UserProfile> CreateAsync(UserProfile user, CommandOptions commandOptions = default,
        CancellationToken cancellationToken = default);

    ValueTask<UserProfile> UpdateAsync(UserProfile user, CommandOptions commandOptions = default,
        CancellationToken cancellationToken = default);

    ValueTask<UserProfile?> DeleteByIdAsync(Guid clientId, CommandOptions commandOptions,
        CancellationToken cancellationToken = default);

    ValueTask<int?> SaveChangesAsync(CommandOptions commandOptions = default,
        CancellationToken cancellationToken = default);
}