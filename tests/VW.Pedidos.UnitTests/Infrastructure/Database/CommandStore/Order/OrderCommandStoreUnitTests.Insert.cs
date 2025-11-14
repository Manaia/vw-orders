using AutoFixture;
using VW.Pedidos.Core.Order.Entity;

namespace VW.Pedidos.UnitTests.Infrastructure.Database.CommandStore.Order
{
    public sealed partial class OrderCommandStoreUnitTests
    {
        [Fact]
        public async Task Insert_Should_Add_Order_To_Database()
        {
            // Arrange
            var entity = _fixture.Create<OrderEntity>();

            // Act
            var result = await _store.Insert(entity);

            // Assert
            Assert.NotEqual(Guid.Empty, result.Id);
            Assert.True(_db.Orders.ContainsKey(result.Id));
        }
    }
}