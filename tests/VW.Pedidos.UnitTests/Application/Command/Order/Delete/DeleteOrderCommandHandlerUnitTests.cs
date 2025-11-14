using AutoFixture;
using Microsoft.Extensions.Logging;
using Moq;
using VW.Pedidos.Command.Order.Delete;
using VW.Pedidos.Contract.Exceptions;
using VW.Pedidos.Contract.Order.Delete.Request;
using VW.Pedidos.Core.Order.Entity;
using VW.Pedidos.Core.Order.Interface;

namespace VW.Pedidos.UnitTests.Application.Command.Order.Delete
{
    public sealed class DeleteOrderCommandHandlerUnitTests
    {
        private readonly Fixture _fixture;

        public DeleteOrderCommandHandlerUnitTests()
        {
            _fixture = new Fixture();
        }

        [Fact]
        public async Task Handle_ShouldDeleteOrder_WhenOrderExists()
        {
            // Arrange
            var request = _fixture.Create<DeleteOrderCommandRequest>();

            var existingOrder = _fixture.Create<OrderEntity>();

            var storeMock = new Mock<IOrderCommandStore>();
            storeMock.Setup(s => s.Get(request.OrderId)).ReturnsAsync(existingOrder);
            storeMock.Setup(s => s.Delete(request.OrderId)).ReturnsAsync(true);

            var handler = new DeleteOrderCommandHandler(
                Mock.Of<ILogger<DeleteOrderCommandHandler>>(),
                storeMock.Object
            );

            // Act
            await handler.Handle(request, CancellationToken.None);

            // Assert
            storeMock.Verify(s => s.Get(request.OrderId), Times.Once);
            storeMock.Verify(s => s.Delete(request.OrderId), Times.Once);
        }

        [Fact]
        public async Task Handle_ShouldThrowBusinessException_WhenOrderDoesNotExist()
        {
            // Arrange
            var request = _fixture.Create<DeleteOrderCommandRequest>();

            var storeMock = new Mock<IOrderCommandStore>();
            storeMock.Setup(s => s.Get(request.OrderId))
                     .ReturnsAsync((OrderEntity?)null);

            var handler = new DeleteOrderCommandHandler(
                Mock.Of<ILogger<DeleteOrderCommandHandler>>(),
                storeMock.Object
            );

            // Act / Assert
            var exception = await Assert.ThrowsAsync<BusinessException>(() =>
                handler.Handle(request, CancellationToken.None));

            Assert.NotNull(exception);

            storeMock.Verify(s => s.Get(request.OrderId), Times.Once);
            storeMock.Verify(s => s.Delete(It.IsAny<Guid>()), Times.Never);
        }
    }
}