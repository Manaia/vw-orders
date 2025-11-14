using Microsoft.Extensions.DependencyInjection;
using VW.Pedidos.CommandStore.Order;
using VW.Pedidos.Core.Order.Interface;

namespace VW.Pedidos.Configuration.CommandStore
{
    internal static class CommandStoreConfiguration
    {
        internal static IServiceCollection AddCommandStoreInjection(this IServiceCollection services)
        {
            services.AddScoped<IOrderCommandStore, OrderCommandStore>();

            return services;
        }
    }
}