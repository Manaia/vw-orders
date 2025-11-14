using AutoFixture;
using Microsoft.Extensions.Logging;
using Moq;
using VW.Pedidos.Core.Enums;
using VW.Pedidos.CrossCutting.Factories.Interface;
using VW.Pedidos.CrossCutting.Factory;

namespace VW.Pedidos.UnitTests.CrossCutting.Factory
{
    public sealed class ShippingCalculationFactoryUnitTests
    {
        private readonly Fixture _fixture;

        public ShippingCalculationFactoryUnitTests()
        {
            _fixture = new Fixture();
        }

        [Fact]
        public void Resolve_ShouldReturnStrategy_WhenStrategyExists()
        {
            // Arrange
            var loggerMock = new Mock<ILogger<ShippingCalculationFactory>>();

            var strategyMock = new Mock<IShippingCalculationStrategy>();
            strategyMock.Setup(s => s.ShippingType).Returns(ShippingTypes.Express);

            var factory = new ShippingCalculationFactory(
                loggerMock.Object,
                new[] { strategyMock.Object }
            );

            // Act
            var result = factory.Resolve(ShippingTypes.Express);

            // Assert
            Assert.Equal(strategyMock.Object, result);
        }

        [Fact]
        public void Resolve_ShouldThrowArgumentException_WhenStrategyDoesNotExist()
        {
            // Arrange
            var loggerMock = new Mock<ILogger<ShippingCalculationFactory>>();

            var strategyMock = new Mock<IShippingCalculationStrategy>();
            strategyMock.Setup(s => s.ShippingType).Returns(ShippingTypes.Standard);

            var factory = new ShippingCalculationFactory(
                loggerMock.Object,
                new[] { strategyMock.Object }
            );

            // Act
            var act = () => factory.Resolve(ShippingTypes.Express);

            // Assert
            var ex = Assert.Throws<ArgumentException>(act);
            Assert.Contains(nameof(ShippingTypes.Express), ex.Message);
        }
    }
}