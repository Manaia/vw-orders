using System.Text.Json.Serialization;
using MediatR;

namespace VW.Pedidos.Contract.Order.Delete.Request
{
    public sealed class DeleteOrderCommandRequest : IRequest
    {
        [JsonIgnore]
        public Guid OrderId { get; set; }

        public DeleteOrderCommandRequest(Guid orderId)
        {
            OrderId = orderId;
        }
    }
}