using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MediatR;
using Microsoft.Extensions.Logging;
using VW.Pedidos.Contract.Exceptions;
using VW.Pedidos.Contract.Order.Insert.Request;
using VW.Pedidos.Contract.Order.Update.Request;
using VW.Pedidos.Core.Order.Entity;
using VW.Pedidos.Core.Order.Interface;
using VW.Pedidos.CrossCutting.Factory.Interface;
using VW.Pedidos.Language;

namespace VW.Pedidos.Command.Order.Update
{
    public sealed class UpdateOrderCommandHandler(
        ILogger<UpdateOrderCommandHandler> logger,
        IShippingCalculationFactory shippingCalculationFactory,
        IOrderCommandStore orderCommandStore
    ) : IRequestHandler<UpdateOrderCommandRequest, UpdateOrderCommandResult>
    {
        public async Task<UpdateOrderCommandResult> Handle(UpdateOrderCommandRequest request, CancellationToken cancellationToken)
        {
            logger.LogInformation("Handling UpdateOrderCommand for Order {OrderId}.", request.OrderId);

            var orderToUpdate = await orderCommandStore.Get(request.OrderId)
                ?? throw new BusinessException(string.Format(BusinessErrors.OrderDoesNotExists, request.OrderId));

            var strategy = shippingCalculationFactory.Resolve(request.ShippingType);
            var shippingCost = strategy.Calculate(request.WeightInKilogram, request.DistanceInKilometers);

            orderToUpdate.ShippingCost = shippingCost;

            logger.LogInformation("Updating order {OrderId}.", request.OrderId);

            var updatedEntity = await orderCommandStore.Update(orderToUpdate);

            logger.LogInformation("Order {OrderId} updated successfully.", request.OrderId);

            return new UpdateOrderCommandResult(
                updatedEntity.Id,
                updatedEntity.ClientId,
                updatedEntity.ShippingType,
                updatedEntity.ShippingCost,
                updatedEntity.CreatedAt,
                updatedEntity.UpdatedAt.GetValueOrDefault()
            );
        }
    }
}
