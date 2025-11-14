using Microsoft.Extensions.DependencyInjection;
using VW.Pedidos.Command.Order.Delete;
using VW.Pedidos.Command.Order.Insert;
using VW.Pedidos.Command.Order.Update;
using VW.Pedidos.Query.Order.Get;

namespace VW.Pedidos.Configuration.Mediatr
{
    internal static class MediatrConfiguration
    {
        internal static void AddMediatrInjection(this IServiceCollection services)
        {
            services
                .RegisterQueryHandlers()
                .RegisterCommandHandlers();
        }

        private static IServiceCollection RegisterQueryHandlers(this IServiceCollection services)
        {
            services.AddMediatR(cfg =>
                cfg.RegisterServicesFromAssembly(typeof(GetOrderQueryHandler).Assembly)
            );

            return services;
        }

        private static IServiceCollection RegisterCommandHandlers(this IServiceCollection services)
        {
            services.AddMediatR(cfg =>
                cfg.RegisterServicesFromAssembly(typeof(InsertOrderCommandHandler).Assembly)
                   .RegisterServicesFromAssembly(typeof(UpdateOrderCommandHandler).Assembly)
                   .RegisterServicesFromAssembly(typeof(DeleteOrderCommandHandler).Assembly)
            );

            return services;
        }
    }
}