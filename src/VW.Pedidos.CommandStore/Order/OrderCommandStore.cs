using System.Diagnostics.CodeAnalysis;
using Microsoft.Extensions.Logging;
using VW.Pedidos.Core.Order.Entity;
using VW.Pedidos.Core.Order.Interface;
using VW.Pedidos.CrossCutting.Database;

namespace VW.Pedidos.CommandStore.Order
{
    public sealed class OrderCommandStore : IOrderCommandStore
    {
        private readonly ILogger<OrderCommandStore> _logger;
        private readonly InMemoryDatabase _db;

        public OrderCommandStore(
            ILogger<OrderCommandStore> logger,
            [NotNull] InMemoryDatabase db
        )
        {
            _logger = logger;
            _db = db;
        }

        public Task<OrderEntity> Insert(OrderEntity entity)
        {
            entity.SetId(Guid.NewGuid());
            entity.SetCreatedAt(DateTime.Now);

            _logger.LogInformation("Inserting order with generated Id {OrderId}.", entity.Id);

            _db.Orders.TryAdd(entity.Id, entity);

            _logger.LogInformation("Order {OrderId} inserted successfully.", entity.Id);

            return Task.FromResult(entity);
        }

        public Task<OrderEntity> Update(OrderEntity entity)
        {
            entity.SetUpdatedAt(DateTime.Now);

            _logger.LogInformation("Attempting to update order {OrderId}.", entity.Id);

            var entityUpdated = _db.Orders.AddOrUpdate(entity.Id, entity, (key, old) => entity);

            _logger.LogInformation("Order {OrderId} updated successfully.", entity.Id);

            return Task.FromResult(entityUpdated);
        }

        public Task<bool> Delete(Guid orderId)
        {
            _logger.LogInformation("Attempting to delete order {OrderId}.", orderId);

            bool isDeleted = _db.Orders.TryRemove(orderId, out _);

            if (isDeleted)
                _logger.LogInformation("Order {OrderId} deleted successfully.", orderId);
            else
                _logger.LogWarning("Order {OrderId} not found. Delete operation skipped.", orderId);

            return Task.FromResult(isDeleted);
        }

        public Task<OrderEntity?> Get(Guid orderId)
        {
            _logger.LogInformation("Fetching order {OrderId}.", orderId);

            _db.Orders.TryGetValue(orderId, out var entity);

            if (entity is null)
            {
                _logger.LogWarning("Order {OrderId} not found.", orderId);
            }
            else
            {
                _logger.LogInformation("Order {OrderId} retrieved successfully.", orderId);
            }

            return Task.FromResult(entity);
        }
    }
}