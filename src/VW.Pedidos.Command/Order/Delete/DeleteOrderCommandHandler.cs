using MediatR;
using Microsoft.Extensions.Logging;
using VW.Pedidos.Contract.Exceptions;
using VW.Pedidos.Contract.Order.Delete.Request;
using VW.Pedidos.Core.Order.Interface;
using VW.Pedidos.Language;

namespace VW.Pedidos.Command.Order.Delete
{
    public sealed class DeleteOrderCommandHandler(
        ILogger<DeleteOrderCommandHandler> logger,
        IOrderCommandStore orderCommandStore
    ) : IRequestHandler<DeleteOrderCommandRequest>
    {
        public async Task Handle(DeleteOrderCommandRequest request, CancellationToken cancellationToken)
        {
            logger.LogInformation("Handling DeleteOrderCommand for Order {OrderId}.", request.OrderId);

            _ = await orderCommandStore.Get(request.OrderId)
                ?? throw new BusinessException(string.Format(BusinessErrors.OrderDoesNotExists, request.OrderId));

            await orderCommandStore.Delete(request.OrderId);

            logger.LogInformation("Order {OrderId} deleted successfully.", request.OrderId);
        }
    }
}