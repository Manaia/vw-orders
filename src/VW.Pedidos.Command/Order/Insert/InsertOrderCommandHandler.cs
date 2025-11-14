using System.Diagnostics.CodeAnalysis;
using MediatR;
using Microsoft.Extensions.Logging;
using VW.Pedidos.Contract.Order.Insert.Request;
using VW.Pedidos.Core.Order.Entity;
using VW.Pedidos.Core.Order.Interface;
using VW.Pedidos.CrossCutting.Factory.Interface;

namespace VW.Pedidos.Command.Order.Insert
{
    public sealed class InsertOrderCommandHandler(
        ILogger<InsertOrderCommandHandler> logger,
        IShippingCalculationFactory shippingCalculationFactory,
        IOrderCommandStore orderCommandStore
    ) : IRequestHandler<InsertOrderCommandRequest, InsertOrderCommandResult>
    {
        public async Task<InsertOrderCommandResult> Handle(InsertOrderCommandRequest request, CancellationToken cancellationToken)
        {
            logger.LogInformation("Handling InsertOrderCommand for Client {ClientId}.", request.ClientId);

            var strategy = shippingCalculationFactory.Resolve(request.ShippingType);

            var shippingCost = strategy.Calculate(request.WeightInKilogram, request.DistanceInKilometers);

            var entity = new OrderEntity(request.ClientId, request.ShippingType, shippingCost);

            logger.LogInformation("Inserting new order for Client {ClientId}.", request.ClientId);

            var insertedEntity = await orderCommandStore.Insert(entity);

            logger.LogInformation("Order {OrderId} inserted successfully.", insertedEntity.Id);

            return new InsertOrderCommandResult(
                insertedEntity.Id,
                insertedEntity.ClientId,
                insertedEntity.ShippingType,
                insertedEntity.ShippingCost,
                insertedEntity.CreatedAt
            );
        }
    }
}