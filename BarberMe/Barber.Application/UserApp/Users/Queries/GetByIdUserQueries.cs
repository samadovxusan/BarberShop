using Barber.Domain.Common.Queries;
using Barber.Domain.Users;

namespace Barber.Application.UserApp.Users.Queries;

public class GetByIdUserQueries:IQuery<Clint>
{
    public Guid Id { get; set; } 
}