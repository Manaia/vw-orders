using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;
using VW.Pedidos.CrossCutting.Factories.Interface;
using VW.Pedidos.CrossCutting.Factory;
using VW.Pedidos.CrossCutting.Factory.Interface;
using VW.Pedidos.CrossCutting.Strategies;

namespace VW.Pedidos.Configuration.CrossCutting
{
    internal static class CrossCuttingConfiguration
    {
        internal static IServiceCollection AddCrossCuttingInjection(this IServiceCollection services)
        {
            services.AddFactoriesInjection()
                    .AddStrategiesInjection();

            return services;
        }

        internal static IServiceCollection AddFactoriesInjection(this IServiceCollection services)
        {
            services.AddScoped<IShippingCalculationFactory, ShippingCalculationFactory>();

            return services;
        }

        internal static IServiceCollection AddStrategiesInjection(this IServiceCollection services)
        {
            services.AddScoped<IShippingCalculationStrategy, StandardShippingStrategy>();
            services.AddScoped<IShippingCalculationStrategy, ExpressShippingStrategy>();
            services.AddScoped<IShippingCalculationStrategy, ScheduledShippingStrategy>();

            return services;
        }
    }
}
