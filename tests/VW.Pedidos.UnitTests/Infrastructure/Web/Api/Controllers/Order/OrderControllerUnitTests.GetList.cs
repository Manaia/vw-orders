using Microsoft.AspNetCore.Mvc;
using Moq;
using VW.Pedidos.Contract.Order.List.Request;
using VW.Pedidos.Core.Enums;

namespace VW.Pedidos.UnitTests.Infrastructure.Web.Api.Controllers.Order
{
    public sealed partial class OrderControllerUnitTests
    {
        [Fact]
        public async Task Get_ShouldReturnOkWithOrders()
        {
            // Arrange
            var expectedOrders = new[]
            {
                new ListOrderQueryResult(Guid.NewGuid(), Guid.NewGuid(), ShippingTypes.Standard, 10, DateTime.Now, null)
            };

            _mediatorMock.Setup(x => x.Send(It.IsAny<ListOrderQueryRequest>(), It.IsAny<CancellationToken>()))
                        .ReturnsAsync(expectedOrders);

            // Act
            var result = await _controller.Get();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var value = Assert.IsAssignableFrom<IEnumerable<ListOrderQueryResult>>(okResult.Value);
            Assert.Single(value);
            Assert.Equal(expectedOrders.First().OrderId, value.First().OrderId);
        }
    }
}