using System.Linq.Expressions;
using Barber.Domain.Common.Commands;
using Barber.Domain.Common.Queries;
using Barber.Domain.Users;
using Barber.Persistence.Caching.Brokers;
using Barber.Persistence.DataContext;
using Barber.Persistence.Repositories.Interface;

namespace Barber.Persistence.Repositories;

public class UserRepository(AppDbContext dbContext, ICacheBroker cacheBroker)
    : EntityRepositoryBase<Clint, AppDbContext>(dbContext, cacheBroker), IUserRepository
{
    private readonly AppDbContext _dbContext = dbContext;

    public new IQueryable<Clint> Get(Expression<Func<Clint, bool>>? predicate = default,
        QueryOptions queryOptions = default)
        => base.Get(predicate, queryOptions);

    public new ValueTask<Clint?> GetByIdAsync(Guid clientId, QueryOptions queryOptions = default,
        CancellationToken cancellationToken = default)
        => base.GetByIdAsync(clientId, queryOptions, cancellationToken);

    public new ValueTask<Clint> CreateAsync(Clint clint, CommandOptions commandOptions = default,
        CancellationToken cancellationToken = default)
        => base.CreateAsync(clint, commandOptions, cancellationToken);

    public new ValueTask<Clint> UpdateAsync(Clint clint, CommandOptions commandOptions = default,
        CancellationToken cancellationToken = default)
        => base.UpdateAsync(clint, commandOptions, cancellationToken);

    public new ValueTask<Clint?> DeleteByIdAsync(Guid clientId, CommandOptions commandOptions,
        CancellationToken cancellationToken = default)
        => base.DeleteByIdAsync(clientId, commandOptions, cancellationToken);

    public async ValueTask<int?> SaveChangesAsync(CommandOptions commandOptions = default,
        CancellationToken cancellationToken = default)
    {
        return await _dbContext.SaveChangesAsync(cancellationToken);
    }
}