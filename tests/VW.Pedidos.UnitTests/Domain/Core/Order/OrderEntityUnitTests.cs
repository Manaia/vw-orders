using VW.Pedidos.Core.Enums;
using VW.Pedidos.Core.Order.Entity;

namespace VW.Pedidos.UnitTests.Domain.Core.Order
{
    public sealed class OrderEntityUnitTests
    {
        [Fact]
        public void Constructor_ShouldInitializeProperties_WhenParametersAreValid()
        {
            // Arrange
            var clientId = Guid.NewGuid();
            var shippingType = ShippingTypes.Standard;
            decimal shippingCost = 10m;

            // Act
            var order = new OrderEntity(clientId, shippingType, shippingCost);

            // Assert
            Assert.Equal(clientId, order.ClientId);
            Assert.Equal(shippingType, order.ShippingType);
            Assert.Equal(shippingCost, order.ShippingCost);
        }

        [Fact]
        public void Constructor_ShouldThrowArgumentNullException_WhenClientIdIsEmpty()
        {
            // Arrange
            var clientId = Guid.Empty;
            var shippingType = ShippingTypes.Standard;
            decimal shippingCost = 10m;

            // Act & Assert
            var ex = Assert.Throws<ArgumentNullException>(() => new OrderEntity(clientId, shippingType, shippingCost));
            Assert.Equal("clientId", ex.ParamName);
        }

        [Fact]
        public void Constructor_ShouldThrowArgumentException_WhenShippingTypeIsInvalid()
        {
            // Arrange
            var clientId = Guid.NewGuid();
            var shippingType = (ShippingTypes)999;
            decimal shippingCost = 10m;

            // Act & Assert
            var ex = Assert.Throws<ArgumentException>(() => new OrderEntity(clientId, shippingType, shippingCost));
            Assert.NotNull(ex);
        }

        [Fact]
        public void Constructor_ShouldThrowArgumentOutOfRangeException_WhenShippingCostIsNegative()
        {
            // Arrange
            var clientId = Guid.NewGuid();
            var shippingType = ShippingTypes.Standard;
            decimal shippingCost = -5m;

            // Act & Assert
            var ex = Assert.Throws<ArgumentOutOfRangeException>(() => new OrderEntity(clientId, shippingType, shippingCost));
            Assert.Equal("shippingCost", ex.ParamName);
        }

        [Fact]
        public void BaseEntity_ShouldSetAndGetPropertiesCorrectly()
        {
            // Arrange
            var entity = new OrderEntity(Guid.NewGuid(), ShippingTypes.Standard, 1m);

            var id = Guid.NewGuid();
            var createdAt = DateTime.UtcNow;
            var updatedAt = createdAt.AddHours(1);

            // Act
            entity.SetId(id);
            entity.SetCreatedAt(createdAt);
            entity.SetUpdatedAt(updatedAt);

            // Assert
            Assert.Equal(id, entity.Id);
            Assert.Equal(createdAt, entity.CreatedAt);
            Assert.Equal(updatedAt, entity.UpdatedAt);
        }
    }
}