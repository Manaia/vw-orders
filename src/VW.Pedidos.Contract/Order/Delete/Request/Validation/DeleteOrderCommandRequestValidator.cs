using VW.Pedidos.Contract.Order.CommonValidation;
using VW.Pedidos.Contract.Order.Delete.Request;

namespace VW.Pedidos.Contract.Order.Delete.Request.Validation
{
    public sealed class DeleteOrderCommandRequestValidator : BaseOrderValidator<DeleteOrderCommandRequest>
    {
        public DeleteOrderCommandRequestValidator()
        {
            RuleForOrderId(x => x.OrderId);
        }
    }
}