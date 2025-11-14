using Microsoft.AspNetCore.Mvc;
using Moq;
using VW.Pedidos.Contract.Order.Get.Request;

namespace VW.Pedidos.UnitTests.Infrastructure.Web.Api.Controllers.Order
{
    public sealed partial class OrderControllerUnitTests
    {
        [Fact]
        public async Task Get_ShouldReturnOk_WhenOrderExists()
        {
            // Arrange
            var orderId = Guid.NewGuid();
            var expectedResult = new GetOrderQueryResult(orderId, Guid.NewGuid(), 0, 10, DateTime.Now, null);

            _mediatorMock
                .Setup(m => m.Send(It.IsAny<GetOrderQueryRequest>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(expectedResult);

            // Act
            var result = await _controller.Get(orderId);

            // Assert
            var ok = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedResult, ok.Value);
        }

        [Fact]
        public async Task Get_ShouldReturnNoContent_WhenOrderDoesNotExist()
        {
            // Arrange
            var orderId = Guid.NewGuid();

            _mediatorMock
                .Setup(m => m.Send(It.IsAny<GetOrderQueryRequest>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync((GetOrderQueryResult?)null);

            // Act
            var result = await _controller.Get(orderId);

            // Assert
            Assert.IsType<NoContentResult>(result);
        }
    }
}