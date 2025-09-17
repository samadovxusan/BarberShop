using System.Linq.Expressions;
using Barber.Domain.Common.Commands;
using Barber.Domain.Common.Queries;
using Barber.Domain.Users;
using Barber.Persistence.Caching.Brokers;
using Barber.Persistence.DataContext;
using Barber.Persistence.Repositories.Interface;

namespace Barber.Persistence.Repositories;

public class UserProfileRepository(AppDbContext dbContext, ICacheBroker cacheBroker)
    : EntityRepositoryBase<UserProfile, AppDbContext>(dbContext, cacheBroker), IUserProfileRepository
{
    private readonly AppDbContext _dbContext = dbContext;

    public new IQueryable<UserProfile> Get(Expression<Func<UserProfile, bool>>? predicate = default,
        QueryOptions queryOptions = default)
        => base.Get(predicate, queryOptions);

    public new ValueTask<UserProfile?> GetByIdAsync(Guid clientId, QueryOptions queryOptions = default,
        CancellationToken cancellationToken = default)
        => base.GetByIdAsync(clientId, queryOptions, cancellationToken);

    public new ValueTask<UserProfile> CreateAsync(UserProfile clint, CommandOptions commandOptions = default,
        CancellationToken cancellationToken = default)
        => base.CreateAsync(clint, commandOptions, cancellationToken);

    public new ValueTask<UserProfile> UpdateAsync(UserProfile clint, CommandOptions commandOptions = default,
        CancellationToken cancellationToken = default)
        => base.UpdateAsync(clint, commandOptions, cancellationToken);

    public new ValueTask<UserProfile?> DeleteByIdAsync(Guid clientId, CommandOptions commandOptions,
        CancellationToken cancellationToken = default)
        => base.DeleteByIdAsync(clientId, commandOptions, cancellationToken);

    public async ValueTask<int?> SaveChangesAsync(CommandOptions commandOptions = default,
        CancellationToken cancellationToken = default)
    {
        return await _dbContext.SaveChangesAsync(cancellationToken);
    }
}