using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoFixture;
using Microsoft.Extensions.Logging;
using Moq;
using VW.Pedidos.CommandStore.Order;
using VW.Pedidos.Core.Enums;
using VW.Pedidos.Core.Order.Entity;
using VW.Pedidos.CrossCutting.Database;
using VW.Pedidos.QueryStore.Order;

namespace VW.Pedidos.UnitTests.Infrastructure.Database.QueryStore.Order
{
    public sealed partial class OrderQueryStoreUnitTests
    {
        private readonly Fixture _fixture;
        private readonly Mock<ILogger<OrderQueryStore>> _loggerMock;
        private readonly InMemoryDatabase _db;
        private readonly OrderQueryStore _store;

        public OrderQueryStoreUnitTests()
        {
            _fixture = new Fixture();

            _fixture.Customize<OrderEntity>(c => c.FromFactory(() =>
                new OrderEntity(
                    _fixture.Create<Guid>(),
                    _fixture.Create<ShippingTypes>(),
                    _fixture.Create<decimal>()
                )
            ));

            _loggerMock = new Mock<ILogger<OrderQueryStore>>();
            _db = new InMemoryDatabase();
            _store = new OrderQueryStore(_loggerMock.Object, _db);
        }
    }
}
