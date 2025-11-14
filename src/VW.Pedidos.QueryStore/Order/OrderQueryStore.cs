using System.Diagnostics.CodeAnalysis;
using MediatR;
using Microsoft.Extensions.Logging;
using VW.Pedidos.Contract.Order.Get.Request;
using VW.Pedidos.Contract.Order.List.Request;
using VW.Pedidos.CrossCutting.Database;
using VW.Pedidos.Query.Order.Interface;

namespace VW.Pedidos.QueryStore.Order
{
    public sealed class OrderQueryStore : IOrderQueryStore
    {
        private readonly ILogger<OrderQueryStore> _logger;
        private readonly InMemoryDatabase _db;
        
        public OrderQueryStore(
            ILogger<OrderQueryStore> logger,
            [NotNull] InMemoryDatabase db
        ) 
        {
            _logger = logger;
            _db = db;
        }

        public Task<GetOrderQueryResult?> Get([NotNull] GetOrderQueryRequest request)
        {
            _logger.LogInformation("Fetching order {OrderId}.", request.OrderId);

            _db.Orders.TryGetValue(request.OrderId, out var entity);

            if (entity is null)
            {
                _logger.LogWarning("Order {OrderId} not found.", request.OrderId);
                return Task.FromResult<GetOrderQueryResult?>(null);
            }

            _logger.LogInformation("Order {OrderId} retrieved successfully.", request.OrderId);

            var result = new GetOrderQueryResult(
                entity.Id,
                entity.ClientId,
                entity.ShippingType,
                entity.ShippingCost,
                entity.CreatedAt,
                entity.UpdatedAt
            );

            return Task.FromResult<GetOrderQueryResult?>(result);
        }

        public Task<IEnumerable<ListOrderQueryResult>> Get()
        {
            _logger.LogInformation("Fetching all orders.");

            var orders = _db.Orders.Values
                .Select(v => new ListOrderQueryResult(
                    v.Id,
                    v.ClientId,
                    v.ShippingType,
                    v.ShippingCost,
                    v.CreatedAt,
                    v.UpdatedAt
                ))
                ?? [];

            _logger.LogInformation("A count of {count} retrieved.", orders.Count());

            return Task.FromResult(orders);
        }
    }
}