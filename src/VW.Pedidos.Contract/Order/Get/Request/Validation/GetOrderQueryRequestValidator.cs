using VW.Pedidos.Contract.Order.CommonValidation;

namespace VW.Pedidos.Contract.Order.Get.Request.Validation
{
    public sealed class GetOrderQueryRequestValidator : BaseOrderValidator<GetOrderQueryRequest>
    {
        public GetOrderQueryRequestValidator()
        {
            RuleForOrderId(x => x.OrderId);
        }
    }
}