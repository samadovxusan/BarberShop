using System.Linq.Expressions;
using Barber.Application.UserApp.Users.Models.RequestModels;
using Barber.Domain.Common.Commands;
using Barber.Domain.Common.Queries;
using Barber.Domain.Users;

namespace Barber.Application.UserApp.Users.Services;

public interface IUserService
{
    IQueryable<Clint> Get(Expression<Func<Clint, bool>>? predicate = default,
        QueryOptions queryOptions = default);

    IQueryable<Clint> Get(UserFilter clientFilter, QueryOptions queryOptions = default);

    ValueTask<Clint?> GetByIdAsync(Guid userId, QueryOptions queryOptions = default,
        CancellationToken cancellationToken = default);

    ValueTask<Clint> CreateAsync(CreateUser user, CommandOptions commandOptions = default,
        CancellationToken cancellationToken = default);

    ValueTask<Clint> UpdateAsync(UpdateUser user, CommandOptions commandOptions = default,
        CancellationToken cancellationToken = default);

    ValueTask<Clint?> DeleteByIdAsync(Guid userId, CommandOptions commandOptions = default,
        CancellationToken cancellationToken = default);

    ValueTask<Clint?> DeleteById(Guid userId, CommandOptions commandOptions = default,
        CancellationToken cancellationToken = default);
}