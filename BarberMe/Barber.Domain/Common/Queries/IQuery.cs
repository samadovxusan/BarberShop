using MediatR;

namespace Barber.Domain.Common.Queries;

public interface IQuery<out TResult> : IRequest<TResult>, IQuery
{
}

public interface IQuery
{
}