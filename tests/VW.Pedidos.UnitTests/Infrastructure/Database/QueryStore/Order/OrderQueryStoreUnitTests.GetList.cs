using VW.Pedidos.Core.Enums;
using VW.Pedidos.Core.Order.Entity;

namespace VW.Pedidos.UnitTests.Infrastructure.Database.QueryStore.Order
{
    public sealed partial class OrderQueryStoreUnitTests
    {
        [Fact]
        public async Task Get_ShouldReturnAllOrders()
        {
            // Arrange
            var order1 = new OrderEntity(Guid.NewGuid(), ShippingTypes.Standard, 10);
            order1.SetId(Guid.NewGuid());

            var order2 = new OrderEntity(Guid.NewGuid(), ShippingTypes.Express, 20);
            order2.SetId(Guid.NewGuid());

            _db.Orders.TryAdd(order1.Id, order1);
            _db.Orders.TryAdd(order2.Id, order2);

            // Act
            var result = await _store.Get();

            // Assert
            Assert.NotNull(result);
            var list = result.ToList();
            Assert.Equal(2, list.Count);
            Assert.Contains(list, x => x.OrderId == order1.Id);
            Assert.Contains(list, x => x.OrderId == order2.Id);
        }

        [Fact]
        public async Task Get_ShouldReturnEmpty_WhenNoOrdersExist()
        {
            // Arrange

            // Act
            var result = await _store.Get();

            // Assert
            Assert.NotNull(result);
            Assert.Empty(result);
        }
    }
}