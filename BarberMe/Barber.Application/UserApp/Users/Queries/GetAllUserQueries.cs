using Barber.Application.UserApp.Users.Models.RequestModels;
using Barber.Domain.Common.Queries;
using Barber.Domain.Users;

namespace Barber.Application.UserApp.Users.Queries;

public record GetAllUserQueries : IQuery<ICollection<Clint>>
{
    public UserFilter Filter { get; set; }
}