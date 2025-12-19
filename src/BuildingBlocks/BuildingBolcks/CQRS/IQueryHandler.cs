using MediatR;

namespace BuildingBolcks.CQRS
{
    public interface IQueryHandler<in TQuery,TResponse>:
        IRequestHandler<TQuery,TResponse>
        where TQuery : IQuery<TResponse>
        where TResponse : notnull
    {
    }
}
