using Barber.Domain.Common.Queries;

namespace Barber.Application.Images.Queries;

public class GetImagesByBarberIdQueries : IQuery<ICollection<Domain.Imagies.Images>>
{
    public Guid BarberId { get; set; }
}