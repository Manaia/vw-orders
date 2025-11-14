using VW.Pedidos.Core.Enums;
using VW.Pedidos.Language;

namespace VW.Pedidos.Core.Order.Entity
{
    public sealed class OrderEntity : BaseEntity
    {
        public Guid ClientId { get; set; }
        public ShippingTypes ShippingType { get; set; }
        public decimal ShippingCost { get; set; }

        public OrderEntity(Guid clientId, ShippingTypes shippingType, decimal shippingCost)
            : base()
        {
            if (clientId == Guid.Empty)
                throw new ArgumentNullException(nameof(clientId));

            if (!Enum.IsDefined(typeof(ShippingTypes), shippingType))
                throw new ArgumentException(BusinessErrors.ShippingTypeIsInvalid, nameof(shippingType));

            ArgumentOutOfRangeException.ThrowIfNegative(shippingCost, nameof(shippingCost));

            ClientId = clientId;
            ShippingType = shippingType;
            ShippingCost = shippingCost;
        }
    }
}