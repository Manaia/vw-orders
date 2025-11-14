using System.Text.Json.Serialization;
using MediatR;

namespace VW.Pedidos.Contract.Order.Get.Request
{
    public sealed class GetOrderQueryRequest : IRequest<GetOrderQueryResult>
    {
        [JsonIgnore]
        public Guid OrderId { get; set; }

        public GetOrderQueryRequest(Guid orderId)
        {
            OrderId = orderId;
        }
    }
}