using System.Collections.Concurrent;
using VW.Pedidos.Core.Order.Entity;

namespace VW.Pedidos.CrossCutting.Database
{
    public class InMemoryDatabase
    {
        public ConcurrentDictionary<Guid, OrderEntity> Orders { get; } = new();
    }
}