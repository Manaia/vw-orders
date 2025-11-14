using AutoFixture;
using VW.Pedidos.Core.Order.Entity;

namespace VW.Pedidos.UnitTests.Infrastructure.Database.CommandStore.Order
{
    public sealed partial class OrderCommandStoreUnitTests
    {
        [Fact]
        public async Task Update_Should_Replace_Order_In_Database()
        {
            // Arrange
            var entity = _fixture.Create<OrderEntity>();
            entity.SetId(Guid.NewGuid());
            _db.Orders.TryAdd(entity.Id, entity);

            entity.ShippingCost = 999;

            // Act
            var result = await _store.Update(entity);

            // Assert
            Assert.Equal(999, result.ShippingCost);
            Assert.Equal(999, _db.Orders[entity.Id].ShippingCost);
        }
    }
}