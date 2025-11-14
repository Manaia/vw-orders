using Microsoft.Extensions.DependencyInjection;
using VW.Pedidos.CrossCutting.Database;

namespace VW.Pedidos.Configuration.Database
{
    internal static class DatabaseConfiguration
    {
        internal static void AddDatabaseInMemoryInjection(this IServiceCollection services)
        {
            services.AddSingleton<InMemoryDatabase>();
        }
    }
}