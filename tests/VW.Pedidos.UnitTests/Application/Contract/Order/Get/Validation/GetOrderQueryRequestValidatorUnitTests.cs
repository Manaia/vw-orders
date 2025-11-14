using FluentValidation.TestHelper;
using VW.Pedidos.Contract.Order.Get.Request;
using VW.Pedidos.Contract.Order.Get.Request.Validation;

namespace VW.Pedidos.UnitTests.Application.Contract.Order.Get.Validation
{
    public sealed class GetOrderQueryRequestValidatorUnitTests
    {
        private readonly GetOrderQueryRequestValidator _validator;

        public GetOrderQueryRequestValidatorUnitTests()
        {
            _validator = new GetOrderQueryRequestValidator();
        }

        [Fact]
        public void Should_HaveValidationError_When_OrderIdIsEmpty()
        {
            var request = new GetOrderQueryRequest(Guid.Empty);

            var result = _validator.TestValidate(request);

            result.ShouldHaveValidationErrorFor(x => x.OrderId);
        }

        [Fact]
        public void Should_PassValidation_When_AllFieldsAreValid()
        {
            var request = new GetOrderQueryRequest(Guid.NewGuid());

            var result = _validator.TestValidate(request);

            result.ShouldNotHaveAnyValidationErrors();
        }
    }
}