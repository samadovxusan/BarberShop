using Barber.Application.UserApp.Users.Queries;
using Barber.Application.UserApp.Users.Services;
using Barber.Domain.Common.Queries;
using Barber.Domain.Users;

namespace Barber.Infrastructure.UserApp.Users.QueriesHandler;

public class GetByIdUserQueriesHandler(IUserService service) : IQueryHandler<GetByIdUserQueries, Clint>
{
    public async Task<Clint> Handle(GetByIdUserQueries request, CancellationToken cancellationToken)
    {
        var result = await service.DeleteByIdAsync(request.Id, cancellationToken: cancellationToken);
        return result;
    }
}