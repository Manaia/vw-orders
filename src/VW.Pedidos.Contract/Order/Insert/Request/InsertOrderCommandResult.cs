using VW.Pedidos.Core.Enums;

namespace VW.Pedidos.Contract.Order.Insert.Request
{
    public sealed class InsertOrderCommandResult
    {
        public Guid OrderId { get; set; }
        public Guid ClientId { get; set; }
        public ShippingTypes ShippingType { get; set; }
        public decimal ShippingCost { get; set; }
        public DateTime CreatedAt { get; set; }

        public InsertOrderCommandResult(Guid orderId, Guid clientId, ShippingTypes shippingType, decimal shippingCost, DateTime createdAt)
        {
            OrderId = orderId;
            ClientId = clientId;
            ShippingType = shippingType;
            ShippingCost = shippingCost;
            CreatedAt = createdAt;
        }
    }
}