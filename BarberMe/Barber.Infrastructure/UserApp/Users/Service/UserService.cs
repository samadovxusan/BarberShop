using System.Linq.Expressions;
using AutoMapper;
using Barber.Application.UserApp.Users.Models.RequestModels;
using Barber.Application.UserApp.Users.Services;
using Barber.Domain.Common.Commands;
using Barber.Domain.Common.Queries;
using Barber.Domain.Users;
using Barber.Persistence.DataContext;
using Barber.Persistence.Extensions;
using Barber.Persistence.Repositories.Interface;

namespace Barber.Infrastructure.UserApp.Users.Service;

public class UserService(IUserRepository userRepository, AppDbContext context, IMapper mapper) : IUserService
{
    public IQueryable<Clint> Get(
        Expression<Func<Clint, bool>>? predicate = default,
        QueryOptions queryOptions = default)
        => userRepository.Get(predicate, queryOptions);

    public IQueryable<Clint> Get(UserFilter clientFilter, QueryOptions queryOptions = default)
        => userRepository.Get(queryOptions: queryOptions).ApplyPagination(clientFilter);

    public ValueTask<Clint?> GetByIdAsync(Guid userId, QueryOptions queryOptions = default,
        CancellationToken cancellationToken = default)
        => userRepository.GetByIdAsync(userId, queryOptions, cancellationToken);

    public async ValueTask<Clint> CreateAsync(CreateUser user,
        CommandOptions commandOptions = default,
        CancellationToken cancellationToken = default)
    {
        var mapUser = mapper.Map<Clint>(user);

        mapUser.PasswordHash = PasswordHelper.HashPassword(user.PasswordHash);

        var result = await userRepository.CreateAsync(mapUser, commandOptions, cancellationToken);
        return result;
    }

    public async ValueTask<Clint> UpdateAsync(UpdateUser user,
        CommandOptions commandOptions = default,
        CancellationToken cancellationToken = default)
    {
        var mapUser = mapper.Map<Clint>(user);
        var result = await userRepository.UpdateAsync(mapUser, commandOptions, cancellationToken);
        return result;
    }

    public ValueTask<Clint?> DeleteByIdAsync(Guid userId, CommandOptions commandOptions = default,
        CancellationToken cancellationToken = default)
        => userRepository.DeleteByIdAsync(userId, commandOptions, cancellationToken);

    public async ValueTask<Clint?> DeleteById(Guid userId, CommandOptions commandOptions = default,
        CancellationToken cancellationToken = default)
    {
        var result = await userRepository.DeleteByIdAsync(userId, commandOptions, cancellationToken);
        return result;
    }
}