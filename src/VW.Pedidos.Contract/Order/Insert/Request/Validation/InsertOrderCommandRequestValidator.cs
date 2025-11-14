using VW.Pedidos.Contract.Order.CommonValidation;
using VW.Pedidos.Contract.Order.Insert.Request;

namespace VW.Pedidos.Contract.Order.Insert.Request.Validation
{
    public sealed class InsertOrderCommandRequestValidator : BaseOrderValidator<InsertOrderCommandRequest>
    {
        public InsertOrderCommandRequestValidator()
        {
            RuleForClientId(x => x.ClientId);
            RuleForShippingType(x => x.ShippingType);
            RuleForWeight(x => x.WeightInKilogram);
            RuleForDistanceInKilometers(x => x.DistanceInKilometers);
        }
    }
}