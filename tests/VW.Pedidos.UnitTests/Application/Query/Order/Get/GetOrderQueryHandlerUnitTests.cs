using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoFixture;
using Moq;
using VW.Pedidos.Contract.Order.Get.Request;
using VW.Pedidos.Query.Order.Get;
using VW.Pedidos.Query.Order.Interface;

namespace VW.Pedidos.UnitTests.Application.Query.Order.Get
{
    public sealed class GetOrderQueryHandlerUnitTests
    {
        private readonly Fixture _fixture;

        public GetOrderQueryHandlerUnitTests()
        {
            _fixture = new Fixture();
        }

        [Fact]
        public async Task Handle_ShouldReturnOrder_WhenOrderExists()
        {
            // Arrange
            var request = _fixture.Create<GetOrderQueryRequest>();
            var expectedResult = _fixture.Create<GetOrderQueryResult>();

            var storeMock = new Mock<IOrderQueryStore>();
            storeMock
                .Setup(s => s.Get(request))
                .ReturnsAsync(expectedResult);

            var handler = new GetOrderQueryHandler(storeMock.Object);

            // Act
            var result = await handler.Handle(request, CancellationToken.None);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(expectedResult.OrderId, result.OrderId);
            Assert.Equal(expectedResult.ClientId, result.ClientId);
            Assert.Equal(expectedResult.ShippingType, result.ShippingType);
            Assert.Equal(expectedResult.ShippingCost, result.ShippingCost);
        }

        [Fact]
        public async Task Handle_ShouldReturnNull_WhenOrderDoesNotExist()
        {
            // Arrange
            var request = _fixture.Create<GetOrderQueryRequest>();

            var storeMock = new Mock<IOrderQueryStore>();
            storeMock
                .Setup(s => s.Get(request))
                .ReturnsAsync((GetOrderQueryResult?)null);

            var handler = new GetOrderQueryHandler(storeMock.Object);

            // Act
            var result = await handler.Handle(request, CancellationToken.None);

            // Assert
            Assert.Null(result);
        }
    }
}
