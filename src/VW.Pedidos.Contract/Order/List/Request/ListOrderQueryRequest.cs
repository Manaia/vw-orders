using MediatR;

namespace VW.Pedidos.Contract.Order.List.Request
{
    public sealed class ListOrderQueryRequest : IRequest<IEnumerable<ListOrderQueryResult>>
    {
    }
}