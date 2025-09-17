using System.Linq.Expressions;
using Barber.Domain.Common.Commands;
using Barber.Domain.Common.Queries;
using Barber.Domain.Users;

namespace Barber.Persistence.Repositories.Interface;

public interface IUserRepository
{
    IQueryable<Clint> Get(Expression<Func<Clint, bool>>? predicate = default, QueryOptions queryOptions = default);

    ValueTask<Clint?> GetByIdAsync(Guid clientId, QueryOptions queryOptions = default,
        CancellationToken cancellationToken = default);

    ValueTask<Clint> CreateAsync(Clint clint, CommandOptions commandOptions = default,
        CancellationToken cancellationToken = default);

    ValueTask<Clint> UpdateAsync(Clint clint, CommandOptions commandOptions = default,
        CancellationToken cancellationToken = default);

    ValueTask<Clint?> DeleteByIdAsync(Guid clientId, CommandOptions commandOptions,
        CancellationToken cancellationToken = default);

    ValueTask<int?> SaveChangesAsync(CommandOptions commandOptions = default,
        CancellationToken cancellationToken = default);
}