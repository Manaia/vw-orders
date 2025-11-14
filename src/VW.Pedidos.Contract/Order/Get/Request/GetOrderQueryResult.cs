using VW.Pedidos.Core.Enums;

namespace VW.Pedidos.Contract.Order.Get.Request
{
    public sealed class GetOrderQueryResult
    {
        public Guid OrderId { get; set; }
        public Guid ClientId { get; set; }
        public ShippingTypes ShippingType { get; set; }
        public decimal ShippingCost { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }

        public GetOrderQueryResult()
        {
            
        }

        public GetOrderQueryResult(Guid orderId, Guid clientId, ShippingTypes shippingType, decimal shippingCost, DateTime createdAt, DateTime? updatedAt)
        {
            OrderId = orderId;
            ClientId = clientId;
            ShippingType = shippingType;
            ShippingCost = shippingCost;
            CreatedAt = createdAt;
            UpdatedAt = updatedAt;
        }
    }
}