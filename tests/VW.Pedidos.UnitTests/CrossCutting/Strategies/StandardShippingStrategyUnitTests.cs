using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoFixture;
using Microsoft.Extensions.Logging;
using Moq;
using VW.Pedidos.Core.AppSettings.Shipping;
using VW.Pedidos.Core.AppSettings;
using VW.Pedidos.CrossCutting.Strategies;
using VW.Pedidos.Core.Enums;

namespace VW.Pedidos.UnitTests.CrossCutting.Strategies
{
    public sealed class StandardShippingStrategyUnitTests
    {
        private readonly Fixture _fixture;

        public StandardShippingStrategyUnitTests()
        {
            _fixture = new Fixture();
        }

        [Fact]
        public void ShippingType_ShouldBeStandardType()
        {
            var settings = _fixture.Build<ApiSettings>();
            var loggerMock = new Mock<ILogger<StandardShippingStrategy>>();

            var strategy = new StandardShippingStrategy(loggerMock.Object, settings.Create());

            Assert.Equal(ShippingTypes.Standard, strategy.ShippingType);
        }

        [Fact]
        public void Calculate_ShouldReturnCorrectCost()
        {
            // Arrange
            var loggerMock = new Mock<ILogger<StandardShippingStrategy>>();

            var settings = _fixture.Build<ApiSettings>()
                .With(s => s.Shipping, new ShippingSettings
                {
                    Standard = _fixture.Build<ShippingTypeBaseSettings>()
                        .With(x => x.WeightMultiplier, _fixture.Create<decimal>())
                        .With(x => x.DistanceMultiplier, _fixture.Create<decimal>())
                        .With(x => x.BaseFee, _fixture.Create<decimal>())
                        .Create()
                })
                .Create();

            var strategy = new StandardShippingStrategy(loggerMock.Object, settings);

            decimal weight = _fixture.Create<decimal>();
            decimal distance = _fixture.Create<decimal>();

            var expected =
                (weight * settings.Shipping.Standard.WeightMultiplier)
                + (distance * settings.Shipping.Standard.DistanceMultiplier)
                + settings.Shipping.Standard.BaseFee;


            // Act
            var result = strategy.Calculate(weight, distance);

            // Assert
            Assert.Equal(expected, result);
        }
    }
}
