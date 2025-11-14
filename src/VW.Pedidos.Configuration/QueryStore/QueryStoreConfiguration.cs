using Microsoft.Extensions.DependencyInjection;
using VW.Pedidos.Query.Order.Interface;
using VW.Pedidos.QueryStore.Order;

namespace VW.Pedidos.Configuration.QueryStore
{
    internal static class QueryStoreConfiguration
    {
        internal static IServiceCollection AddQueryStoreInjection(this IServiceCollection services)
        {
            services.AddScoped<IOrderQueryStore, OrderQueryStore>();

            return services;
        }
    }
}