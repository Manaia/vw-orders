using FluentValidation.TestHelper;
using VW.Pedidos.Contract.Order.Delete.Request;
using VW.Pedidos.Contract.Order.Delete.Request.Validation;

namespace VW.Pedidos.UnitTests.Application.Contract.Order.Delete.Validation
{
    public sealed class DeleteOrderCommandRequestValidatorUnitTests
    {
        private readonly DeleteOrderCommandRequestValidator _validator = new();

        [Fact]
        public void Should_HaveValidationError_When_OrderIdIsEmpty()
        {
            var request = new DeleteOrderCommandRequest(Guid.Empty);

            var result = _validator.TestValidate(request);

            result.ShouldHaveValidationErrorFor(x => x.OrderId);
        }

        [Fact]
        public void Should_PassValidation_When_AllFieldsAreValid()
        {
            var request = new DeleteOrderCommandRequest(Guid.NewGuid());

            var result = _validator.TestValidate(request);

            result.ShouldNotHaveAnyValidationErrors();
        }
    }
}