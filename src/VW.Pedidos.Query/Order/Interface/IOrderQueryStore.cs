using System.Diagnostics.CodeAnalysis;
using VW.Pedidos.Contract.Order.Get.Request;
using VW.Pedidos.Contract.Order.List.Request;

namespace VW.Pedidos.Query.Order.Interface
{
    public interface IOrderQueryStore
    {
        Task<GetOrderQueryResult?> Get([NotNull] GetOrderQueryRequest request);
        Task<IEnumerable<ListOrderQueryResult>> Get();
    }
}