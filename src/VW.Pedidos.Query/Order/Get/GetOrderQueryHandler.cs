using MediatR;
using VW.Pedidos.Contract.Order.Get.Request;
using VW.Pedidos.Query.Order.Interface;

namespace VW.Pedidos.Query.Order.Get
{
    public sealed class GetOrderQueryHandler(
        IOrderQueryStore orderQueryStore
    ) : IRequestHandler<GetOrderQueryRequest, GetOrderQueryResult?>
    {
        public async Task<GetOrderQueryResult?> Handle(GetOrderQueryRequest request, CancellationToken cancellationToken)
        {
            return await orderQueryStore.Get(request);
        }
    }
}