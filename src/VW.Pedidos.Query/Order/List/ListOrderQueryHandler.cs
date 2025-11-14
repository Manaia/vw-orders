using MediatR;
using VW.Pedidos.Contract.Order.List.Request;
using VW.Pedidos.Query.Order.Interface;

namespace VW.Pedidos.Query.Order.List
{
    public sealed class ListOrderQueryHandler(
        IOrderQueryStore orderQueryStore
    ) : IRequestHandler<ListOrderQueryRequest, IEnumerable<ListOrderQueryResult>>
    {
        public async Task<IEnumerable<ListOrderQueryResult>> Handle(ListOrderQueryRequest request, CancellationToken cancellationToken)
        {
            return await orderQueryStore.Get();
        }
    }
}