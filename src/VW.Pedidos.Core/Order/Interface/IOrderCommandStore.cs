using VW.Pedidos.Core.Order.Entity;

namespace VW.Pedidos.Core.Order.Interface
{
    public interface IOrderCommandStore
    {
        Task<OrderEntity> Insert(OrderEntity entity);

        Task<OrderEntity> Update(OrderEntity entity);

        Task<bool> Delete(Guid orderId);

        Task<OrderEntity?> Get(Guid orderId);
    }
}