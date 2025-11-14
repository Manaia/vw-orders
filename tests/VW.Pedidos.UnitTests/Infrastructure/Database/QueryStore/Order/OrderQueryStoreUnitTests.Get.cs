using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoFixture;
using VW.Pedidos.Contract.Order.Get.Request;
using VW.Pedidos.Core.Order.Entity;

namespace VW.Pedidos.UnitTests.Infrastructure.Database.QueryStore.Order
{
    public sealed partial class OrderQueryStoreUnitTests
    {
        [Fact]
        public async Task Get_Should_Return_Result_When_Order_Exists()
        {
            // Arrange
            var entity = _fixture.Create<OrderEntity>();
            entity.SetId(Guid.NewGuid());
            _db.Orders.TryAdd(entity.Id, entity);

            var request = new GetOrderQueryRequest(entity.Id);

            // Act
            var result = await _store.Get(request);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(entity.Id, result!.OrderId);
            Assert.Equal(entity.ClientId, result.ClientId);
            Assert.Equal(entity.ShippingType, result.ShippingType);
            Assert.Equal(entity.ShippingCost, result.ShippingCost);
        }

        [Fact]
        public async Task Get_Should_Return_Null_When_Order_Does_Not_Exist()
        {
            // Arrange
            var request = new GetOrderQueryRequest(Guid.NewGuid());

            // Act
            var result = await _store.Get(request);

            // Assert
            Assert.Null(result);
        }
    }
}
