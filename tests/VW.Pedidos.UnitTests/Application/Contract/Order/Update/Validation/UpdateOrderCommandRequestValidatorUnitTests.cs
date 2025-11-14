using FluentValidation.TestHelper;
using VW.Pedidos.Contract.Order.Update.Request;
using VW.Pedidos.Contract.Order.Update.Request.Validation;
using VW.Pedidos.Core.Enums;

namespace VW.Pedidos.UnitTests.Application.Contract.Order.Update.Validation
{
    public sealed class UpdateOrderCommandRequestValidatorUnitTests
    {
        private readonly UpdateOrderCommandRequestValidator _validator = new();

        [Fact]
        public void Should_HaveValidationError_When_OrderIdIsEmpty()
        {
            var request = new UpdateOrderCommandRequest();
            request.SetOrderId(Guid.Empty);

            var result = _validator.TestValidate(request);

            result.ShouldHaveValidationErrorFor(x => x.OrderId);
        }

        [Fact]
        public void Should_HaveValidationError_When_ClientIdIsEmpty()
        {
            var request = new UpdateOrderCommandRequest { ClientId = Guid.Empty };

            var result = _validator.TestValidate(request);

            result.ShouldHaveValidationErrorFor(x => x.ClientId);
        }

        [Theory]
        [InlineData(-1)]
        [InlineData(0)]
        public void Should_HaveValidationError_When_WeightIsNotGreaterThanZero(decimal weight)
        {
            var request = new UpdateOrderCommandRequest
            {
                ClientId = Guid.NewGuid(),
                ShippingType = ShippingTypes.Standard,
                DistanceInKilometers = 10,
                WeightInKilogram = weight
            };

            request.SetOrderId(Guid.NewGuid());

            var result = _validator.TestValidate(request);

            result.ShouldHaveValidationErrorFor(x => x.WeightInKilogram);
        }

        [Theory]
        [InlineData(-1)]
        [InlineData(0)]
        public void Should_HaveValidationError_When_DistanceIsNotGreaterThanZero(decimal distance)
        {
            var request = new UpdateOrderCommandRequest
            {
                ClientId = Guid.NewGuid(),
                ShippingType = ShippingTypes.Standard,
                WeightInKilogram = 10,
                DistanceInKilometers = distance
            };

            request.SetOrderId(Guid.NewGuid());

            var result = _validator.TestValidate(request);

            result.ShouldHaveValidationErrorFor(x => x.DistanceInKilometers);
        }

        [Fact]
        public void Should_PassValidation_When_AllFieldsAreValid()
        {
            var request = new UpdateOrderCommandRequest
            {
                ClientId = Guid.NewGuid(),
                ShippingType = ShippingTypes.Standard,
                WeightInKilogram = 0.1m,
                DistanceInKilometers = 0.1m
            };

            request.SetOrderId(Guid.NewGuid());

            var result = _validator.TestValidate(request);

            result.ShouldNotHaveAnyValidationErrors();
        }
    }
}