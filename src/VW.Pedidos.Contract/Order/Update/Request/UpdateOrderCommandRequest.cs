using System.Text.Json.Serialization;
using MediatR;
using VW.Pedidos.Core.Enums;

namespace VW.Pedidos.Contract.Order.Update.Request
{
    public sealed class UpdateOrderCommandRequest : IRequest<UpdateOrderCommandResult>
    {
        [JsonIgnore]
        public Guid OrderId { get; private set; }

        public Guid ClientId { get; set; }
        public ShippingTypes ShippingType { get; set; }
        public decimal WeightInKilogram { get; set; }
        public decimal DistanceInKilometers { get; set; }

        public void SetOrderId(Guid orderId) => OrderId = orderId;
    }
}