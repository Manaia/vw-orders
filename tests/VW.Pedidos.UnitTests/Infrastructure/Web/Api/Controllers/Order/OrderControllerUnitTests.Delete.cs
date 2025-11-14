using Microsoft.AspNetCore.Mvc;
using Moq;
using VW.Pedidos.Contract.Order.Delete.Request;

namespace VW.Pedidos.UnitTests.Infrastructure.Web.Api.Controllers.Order
{
    public sealed partial class OrderControllerUnitTests
    {
        [Fact]
        public async Task Delete_ShouldReturnNoContent()
        {
            // Arrange
            var orderId = Guid.NewGuid();

            _mediatorMock
                .Setup(m => m.Send(It.IsAny<DeleteOrderCommandRequest>(), It.IsAny<CancellationToken>()))
                .Returns(Task.CompletedTask);

            // Act
            var result = await _controller.Delete(orderId);

            // Assert
            Assert.IsType<NoContentResult>(result);
        }
    }
}