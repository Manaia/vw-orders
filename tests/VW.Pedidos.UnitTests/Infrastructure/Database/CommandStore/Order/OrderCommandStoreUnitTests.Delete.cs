using AutoFixture;
using VW.Pedidos.Core.Order.Entity;

namespace VW.Pedidos.UnitTests.Infrastructure.Database.CommandStore.Order
{
    public sealed partial class OrderCommandStoreUnitTests
    {
        [Fact]
        public async Task Delete_Should_Remove_Order_When_Exists()
        {
            // Arrange
            var entity = _fixture.Create<OrderEntity>();
            entity.SetId(Guid.NewGuid());
            _db.Orders.TryAdd(entity.Id, entity);

            // Act
            var result = await _store.Delete(entity.Id);

            // Assert
            Assert.True(result);
            Assert.False(_db.Orders.ContainsKey(entity.Id));
        }

        [Fact]
        public async Task Delete_Should_Return_False_When_Order_Does_Not_Exist()
        {
            // Arrange
            var orderId = Guid.NewGuid();

            // Act
            var result = await _store.Delete(orderId);

            // Assert
            Assert.False(result);
        }
    }
}