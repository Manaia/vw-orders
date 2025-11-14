using AutoFixture;
using Microsoft.Extensions.Logging;
using Moq;
using VW.Pedidos.Core.AppSettings;
using VW.Pedidos.Core.AppSettings.Shipping;
using VW.Pedidos.Core.Enums;
using VW.Pedidos.CrossCutting.Strategies;

namespace VW.Pedidos.UnitTests.CrossCutting.Strategies
{
    public sealed class ExpressShippingStrategyUnitTests
    {
        private readonly Fixture _fixture;

        public ExpressShippingStrategyUnitTests()
        {
            _fixture = new Fixture();
        }

        [Fact]
        public void ShippingType_ShouldBeExpressType()
        {
            var settings = _fixture.Build<ApiSettings>();
            var loggerMock = new Mock<ILogger<ExpressShippingStrategy>>();

            var strategy = new ExpressShippingStrategy(loggerMock.Object, settings.Create());

            Assert.Equal(ShippingTypes.Express, strategy.ShippingType);
        }

        [Fact]
        public void Calculate_ShouldReturnCorrectCost()
        {
            // Arrange
            var loggerMock = new Mock<ILogger<ExpressShippingStrategy>>();

            var settings = _fixture.Build<ApiSettings>()
                .With(s => s.Shipping, new ShippingSettings
                {
                    Express = _fixture.Build<ShippingTypeBaseSettings>()
                        .With(x => x.WeightMultiplier, _fixture.Create<decimal>())
                        .With(x => x.DistanceMultiplier, _fixture.Create<decimal>())
                        .With(x => x.BaseFee, _fixture.Create<decimal>())
                        .Create()
                })
                .Create();

            var strategy = new ExpressShippingStrategy(loggerMock.Object, settings);

            decimal weight = _fixture.Create<decimal>();
            decimal distance = _fixture.Create<decimal>();

            var expected =
                (weight * settings.Shipping.Express.WeightMultiplier)
                + (distance * settings.Shipping.Express.DistanceMultiplier)
                + settings.Shipping.Express.BaseFee;

            // Act
            var result = strategy.Calculate(weight, distance);

            // Assert
            Assert.Equal(expected, result);
        }
    }
}