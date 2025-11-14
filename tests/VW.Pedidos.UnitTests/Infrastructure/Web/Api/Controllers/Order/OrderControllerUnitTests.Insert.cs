using Microsoft.AspNetCore.Mvc;
using Moq;
using VW.Pedidos.Api.Controllers;
using VW.Pedidos.Contract.Order.Insert.Request;
using VW.Pedidos.Core.Enums;

namespace VW.Pedidos.UnitTests.Infrastructure.Web.Api.Controllers.Order
{
    public sealed partial class OrderControllerUnitTests
    {
        [Fact]
        public async Task Insert_ShouldReturnCreatedAtAction()
        {
            // Arrange
            var expected = new InsertOrderCommandResult(Guid.NewGuid(), Guid.NewGuid(), ShippingTypes.Standard, 10, new DateTime());

            _mediatorMock
                .Setup(m => m.Send(It.IsAny<InsertOrderCommandRequest>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(expected);

            var request = new InsertOrderCommandRequest {
                ClientId = Guid.NewGuid(),
                ShippingType = ShippingTypes.Standard,
                WeightInKilogram = 10,
                DistanceInKilometers = 50 
            };

            // Act
            var result = await _controller.Insert(request);

            // Assert
            var created = Assert.IsType<CreatedAtActionResult>(result);

            Assert.Equal(nameof(OrderController.Get), created.ActionName);

            Assert.Equal(expected, created.Value);
        }
    }
}