using AutoFixture;
using Microsoft.Extensions.Logging;
using Moq;
using VW.Pedidos.Command.Order.Update;
using VW.Pedidos.Contract.Exceptions;
using VW.Pedidos.Contract.Order.Update.Request;
using VW.Pedidos.Core.Enums;
using VW.Pedidos.Core.Order.Entity;
using VW.Pedidos.Core.Order.Interface;
using VW.Pedidos.CrossCutting.Factories.Interface;
using VW.Pedidos.CrossCutting.Factory.Interface;

namespace VW.Pedidos.UnitTests.Application.Command.Order.Update
{
    public sealed class UpdateOrderCommandHandlerUnitTests
    {
        private readonly Fixture _fixture;

        public UpdateOrderCommandHandlerUnitTests()
        {
            _fixture = new Fixture();
        }

        [Fact]
        public async Task Handle_ShouldUpdateOrder_WhenOrderExists()
        {
            // Arrange
            var request = _fixture.Create<UpdateOrderCommandRequest>();

            var existingOrder = _fixture.Create<OrderEntity>();

            var expectedShippingCost = _fixture.Create<decimal>();

            var strategyMock = new Mock<IShippingCalculationStrategy>();
            strategyMock.Setup(s => s.Calculate(request.WeightInKilogram, request.DistanceInKilometers))
                        .Returns(expectedShippingCost);

            strategyMock.SetupGet(s => s.ShippingType).Returns(request.ShippingType);

            var factoryMock = new Mock<IShippingCalculationFactory>();
            factoryMock.Setup(f => f.Resolve(request.ShippingType))
                       .Returns(strategyMock.Object);

            var storeMock = new Mock<IOrderCommandStore>();
            storeMock.Setup(s => s.Get(request.OrderId)).ReturnsAsync(existingOrder);
            storeMock.Setup(s => s.Update(It.IsAny<OrderEntity>()))
                     .ReturnsAsync((OrderEntity e) => e);

            var handler = new UpdateOrderCommandHandler(
                Mock.Of<ILogger<UpdateOrderCommandHandler>>(),
                factoryMock.Object,
                storeMock.Object
            );

            // Act
            var result = await handler.Handle(request, CancellationToken.None);

            // Assert
            Assert.NotNull(result);

            storeMock.Verify(s => s.Get(request.OrderId), Times.Once);
            storeMock.Verify(s => s.Update(It.IsAny<OrderEntity>()), Times.Once);
            factoryMock.Verify(f => f.Resolve(request.ShippingType), Times.Once);
            strategyMock.Verify(s => s.Calculate(request.WeightInKilogram, request.DistanceInKilometers), Times.Once);
        }

        [Fact]
        public async Task Handle_ShouldThrowBusinessException_WhenOrderDoesNotExist()
        {
            // Arrange
            var request = _fixture.Create<UpdateOrderCommandRequest>();

            var factoryMock = new Mock<IShippingCalculationFactory>();
            var storeMock = new Mock<IOrderCommandStore>();

            storeMock.Setup(s => s.Get(request.OrderId))
                     .ReturnsAsync((OrderEntity?)null);

            var handler = new UpdateOrderCommandHandler(
                Mock.Of<ILogger<UpdateOrderCommandHandler>>(),
                factoryMock.Object,
                storeMock.Object
            );

            // Act / Assert
            var exception = await Assert.ThrowsAsync<BusinessException>(() =>
                handler.Handle(request, CancellationToken.None));

            Assert.Contains("does not exist", exception.Message, StringComparison.OrdinalIgnoreCase);

            storeMock.Verify(s => s.Get(request.OrderId), Times.Once);
            storeMock.Verify(s => s.Update(It.IsAny<OrderEntity>()), Times.Never);
            factoryMock.Verify(f => f.Resolve(It.IsAny<ShippingTypes>()), Times.Never);
        }
    }
}