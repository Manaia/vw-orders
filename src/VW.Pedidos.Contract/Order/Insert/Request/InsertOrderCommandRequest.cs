using MediatR;
using VW.Pedidos.Core.Enums;

namespace VW.Pedidos.Contract.Order.Insert.Request
{
    public sealed class InsertOrderCommandRequest : IRequest<InsertOrderCommandResult>
    {
        public Guid ClientId { get; set; }
        public ShippingTypes ShippingType { get; set; }
        public decimal WeightInKilogram { get; set; }
        public decimal DistanceInKilometers { get; set; }
    }
}