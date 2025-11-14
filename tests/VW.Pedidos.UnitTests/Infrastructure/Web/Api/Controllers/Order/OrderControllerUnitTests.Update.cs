using Microsoft.AspNetCore.Mvc;
using Moq;
using VW.Pedidos.Contract.Order.Update.Request;
using VW.Pedidos.Core.Enums;

namespace VW.Pedidos.UnitTests.Infrastructure.Web.Api.Controllers.Order
{
    public sealed partial class OrderControllerUnitTests
    {
        [Fact]
        public async Task Update_ShouldReturnOk()
        {
            // Arrange
            var orderId = Guid.NewGuid();
            var expected = new UpdateOrderCommandResult(orderId, Guid.NewGuid(), ShippingTypes.Standard, 10, new DateTime(), new DateTime());

            _mediatorMock
                .Setup(m => m.Send(It.IsAny<UpdateOrderCommandRequest>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(expected);

            var request = new UpdateOrderCommandRequest
            {
                ClientId = Guid.NewGuid(),
                ShippingType = ShippingTypes.Standard,
                WeightInKilogram = 10,
                DistanceInKilometers = 50
            };
            // Act
            var result = await _controller.Update(orderId, request);

            // Assert
            var ok = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expected, ok.Value);
        }
    }
}