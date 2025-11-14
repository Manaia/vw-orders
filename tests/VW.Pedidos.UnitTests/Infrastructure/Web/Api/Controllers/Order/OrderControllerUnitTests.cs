using MediatR;
using Moq;
using VW.Pedidos.Api.Controllers;

namespace VW.Pedidos.UnitTests.Infrastructure.Web.Api.Controllers.Order
{
    public sealed partial class OrderControllerUnitTests
    {
        private readonly Mock<IMediator> _mediatorMock;
        private readonly OrderController _controller;

        public OrderControllerUnitTests()
        {
            _mediatorMock = new Mock<IMediator>();
            _controller = new OrderController(_mediatorMock.Object);
        }
    }
}