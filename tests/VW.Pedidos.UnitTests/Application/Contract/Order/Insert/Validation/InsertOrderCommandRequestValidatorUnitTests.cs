using FluentValidation.TestHelper;
using VW.Pedidos.Contract.Order.Insert.Request;
using VW.Pedidos.Contract.Order.Insert.Request.Validation;
using VW.Pedidos.Core.Enums;

namespace VW.Pedidos.UnitTests.Application.Contract.Order.Insert.Validation
{
    public sealed class InsertOrderCommandRequestValidatorUnitTests
    {
        private readonly InsertOrderCommandRequestValidator _validator = new();

        [Fact]
        public void Should_HaveValidationError_When_ClientIdIsEmpty()
        {
            var request = new InsertOrderCommandRequest { ClientId = Guid.Empty };

            var result = _validator.TestValidate(request);

            result.ShouldHaveValidationErrorFor(x => x.ClientId);
        }

        [Theory]
        [InlineData(-1)]
        [InlineData(0)]
        public void Should_HaveValidationError_When_WeightIsNotGreaterThanZero(decimal weight)
        {
            var request = new InsertOrderCommandRequest
            {
                ClientId = Guid.NewGuid(),
                ShippingType = ShippingTypes.Standard,
                DistanceInKilometers = 10,
                WeightInKilogram = weight
            };

            var result = _validator.TestValidate(request);

            result.ShouldHaveValidationErrorFor(x => x.WeightInKilogram);
        }

        [Theory]
        [InlineData(-1)]
        [InlineData(0)]
        public void Should_HaveValidationError_When_DistanceIsNotGreaterThanZero(decimal distance)
        {
            var request = new InsertOrderCommandRequest
            {
                ClientId = Guid.NewGuid(),
                ShippingType = ShippingTypes.Standard,
                WeightInKilogram = 10,
                DistanceInKilometers = distance
            };

            var result = _validator.TestValidate(request);

            result.ShouldHaveValidationErrorFor(x => x.DistanceInKilometers);
        }

        [Fact]
        public void Should_PassValidation_When_AllFieldsAreValid()
        {
            var request = new InsertOrderCommandRequest
            {
                ClientId = Guid.NewGuid(),
                ShippingType = ShippingTypes.Standard,
                WeightInKilogram = 0.1m,
                DistanceInKilometers = 0.1m
            };

            var result = _validator.TestValidate(request);

            result.ShouldNotHaveAnyValidationErrors();
        }
    }
}