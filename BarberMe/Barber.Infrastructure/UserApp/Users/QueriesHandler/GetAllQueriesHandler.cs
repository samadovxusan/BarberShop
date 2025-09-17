using Barber.Application.UserApp.Users.Queries;
using Barber.Application.UserApp.Users.Services;
using Barber.Domain.Common.Queries;
using Barber.Domain.Users;
using Microsoft.EntityFrameworkCore;

namespace Barber.Infrastructure.UserApp.Users.QueriesHandler;

public class GetAllQueriesHandler(IUserService service) : IQueryHandler<GetAllUserQueries, ICollection<Clint>>
{
    public async Task<ICollection<Clint>> Handle(GetAllUserQueries request,
        CancellationToken cancellationToken)
    {
        var result = await service
            .Get(request.Filter, new QueryOptions() { TrackingMode = QueryTrackingMode.AsNoTracking })
            .ToListAsync(cancellationToken);
        return result;
    }
}