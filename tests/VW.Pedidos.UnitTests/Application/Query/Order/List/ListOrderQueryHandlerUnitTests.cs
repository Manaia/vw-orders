using Moq;
using VW.Pedidos.Contract.Order.List.Request;
using VW.Pedidos.Core.Enums;
using VW.Pedidos.Query.Order.Interface;
using VW.Pedidos.Query.Order.List;

namespace VW.Pedidos.UnitTests.Application.Query.Order.List
{
    public sealed class ListOrderQueryHandlerUnitTests
    {
        [Fact]
        public async Task Handle_ShouldReturnAllOrders()
        {
            // Arrange
            var ordersMock = new Mock<IOrderQueryStore>();
            var expectedOrders = new[]
            {
                new ListOrderQueryResult(Guid.NewGuid(), Guid.NewGuid(), ShippingTypes.Standard, 10, DateTime.UtcNow, null)
            };

            ordersMock.Setup(x => x.Get()).ReturnsAsync(expectedOrders);

            var handler = new ListOrderQueryHandler(ordersMock.Object);

            var request = new ListOrderQueryRequest();

            // Act
            var result = await handler.Handle(request, CancellationToken.None);

            // Assert
            Assert.NotNull(result);
            Assert.Single(result);
            Assert.Equal(expectedOrders.First().OrderId, result.First().OrderId);
        }
    }
}