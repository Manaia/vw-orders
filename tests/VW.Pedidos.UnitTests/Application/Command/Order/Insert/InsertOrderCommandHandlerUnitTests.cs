using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoFixture;
using Microsoft.Extensions.Logging;
using Moq;
using VW.Pedidos.Command.Order.Insert;
using VW.Pedidos.Contract.Order.Insert.Request;
using VW.Pedidos.Core.Order.Entity;
using VW.Pedidos.Core.Order.Interface;
using VW.Pedidos.CrossCutting.Factories.Interface;
using VW.Pedidos.CrossCutting.Factory.Interface;

namespace VW.Pedidos.UnitTests.Application.Command.Order.Insert
{
    public sealed class InsertOrderCommandHandlerUnitTests
    {
        private readonly Fixture _fixture;

        public InsertOrderCommandHandlerUnitTests()
        {
            _fixture = new Fixture();
        }

        [Fact]
        public async Task Handle_ShouldInsertOrder_WhenValidRequest()
        {
            // Arrange
            var request = _fixture.Create<InsertOrderCommandRequest>();

            var expectedShippingCost = _fixture.Create<decimal>();

            var strategyMock = new Mock<IShippingCalculationStrategy>();
            strategyMock.Setup(s => s.Calculate(request.WeightInKilogram, request.DistanceInKilometers))
                        .Returns(expectedShippingCost);
            strategyMock.SetupGet(s => s.ShippingType).Returns(request.ShippingType);

            var factoryMock = new Mock<IShippingCalculationFactory>();
            factoryMock.Setup(f => f.Resolve(request.ShippingType))
                       .Returns(strategyMock.Object);

            var orderInserted = _fixture.Create<OrderEntity>();

            var storeMock = new Mock<IOrderCommandStore>();
            storeMock.Setup(s => s.Insert(It.IsAny<OrderEntity>()))
                     .ReturnsAsync(orderInserted);

            var handler = new InsertOrderCommandHandler(
                Mock.Of<ILogger<InsertOrderCommandHandler>>(),
                factoryMock.Object,
                storeMock.Object
            );

            // Act
            var result = await handler.Handle(request, CancellationToken.None);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(orderInserted.Id, result.OrderId);
            Assert.Equal(orderInserted.ClientId, result.ClientId);
            Assert.Equal(orderInserted.ShippingType, result.ShippingType);
            Assert.Equal(orderInserted.ShippingCost, result.ShippingCost);

            factoryMock.Verify(f => f.Resolve(request.ShippingType), Times.Once);
            strategyMock.Verify(s => s.Calculate(request.WeightInKilogram, request.DistanceInKilometers), Times.Once);
            storeMock.Verify(s => s.Insert(It.IsAny<OrderEntity>()), Times.Once);
        }
    }
}
