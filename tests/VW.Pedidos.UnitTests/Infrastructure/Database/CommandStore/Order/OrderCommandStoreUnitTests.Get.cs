using AutoFixture;
using VW.Pedidos.Core.Order.Entity;

namespace VW.Pedidos.UnitTests.Infrastructure.Database.CommandStore.Order
{
    public sealed partial class OrderCommandStoreUnitTests
    {
        [Fact]
        public async Task Get_Should_Return_Order_When_Exists()
        {
            // Arrange
            var entity = _fixture.Create<OrderEntity>();
            entity.SetId(Guid.NewGuid());
            _db.Orders.TryAdd(entity.Id, entity);

            // Act
            var result = await _store.Get(entity.Id);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(entity.Id, result!.Id);
        }

        [Fact]
        public async Task Get_Should_Return_Null_When_Not_Found()
        {
            // Arrange
            var orderId = Guid.NewGuid();

            // Act
            var result = await _store.Get(orderId);

            // Assert
            Assert.Null(result);
        }
    }
}