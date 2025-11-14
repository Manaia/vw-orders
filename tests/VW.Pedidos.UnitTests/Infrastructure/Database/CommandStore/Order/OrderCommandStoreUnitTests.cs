using AutoFixture;
using Microsoft.Extensions.Logging;
using Moq;
using VW.Pedidos.CommandStore.Order;
using VW.Pedidos.Core.Enums;
using VW.Pedidos.Core.Order.Entity;
using VW.Pedidos.CrossCutting.Database;

namespace VW.Pedidos.UnitTests.Infrastructure.Database.CommandStore.Order
{
    public sealed partial class OrderCommandStoreUnitTests
    {
        private readonly Fixture _fixture;
        private readonly Mock<ILogger<OrderCommandStore>> _loggerMock;
        private readonly InMemoryDatabase _db;
        private readonly OrderCommandStore _store;

        public OrderCommandStoreUnitTests()
        {
            _fixture = new Fixture();

            _fixture.Customize<OrderEntity>(c => c.FromFactory(() =>
                new OrderEntity(
                    _fixture.Create<Guid>(),
                    _fixture.Create<ShippingTypes>(),
                    _fixture.Create<decimal>()
                )
            ));

            _loggerMock = new Mock<ILogger<OrderCommandStore>>();
            _db = new InMemoryDatabase();
            _store = new OrderCommandStore(_loggerMock.Object, _db);
        }
    }
}
