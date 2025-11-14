using FluentValidation;
using VW.Pedidos.Contract.Order.CommonValidation;
using VW.Pedidos.Contract.Order.Update.Request;
using VW.Pedidos.Language;

namespace VW.Pedidos.Contract.Order.Update.Request.Validation
{
    public sealed class UpdateOrderCommandRequestValidator : BaseOrderValidator<UpdateOrderCommandRequest>
    {
        public UpdateOrderCommandRequestValidator()
        {
            RuleForOrderId(x => x.OrderId);
            RuleForClientId(x => x.ClientId);
            RuleForShippingType(x => x.ShippingType);
            RuleForWeight(x => x.WeightInKilogram);
            RuleForDistanceInKilometers(x => x.DistanceInKilometers);
        }
    }
}