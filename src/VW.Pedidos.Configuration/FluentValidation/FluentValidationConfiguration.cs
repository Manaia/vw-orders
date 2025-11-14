using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using VW.Pedidos.Contract.Order.Delete.Request;
using VW.Pedidos.Contract.Order.Delete.Request.Validation;
using VW.Pedidos.Contract.Order.Get.Request;
using VW.Pedidos.Contract.Order.Get.Request.Validation;
using VW.Pedidos.Contract.Order.Insert.Request;
using VW.Pedidos.Contract.Order.Insert.Request.Validation;
using VW.Pedidos.Contract.Order.Update.Request;
using VW.Pedidos.Contract.Order.Update.Request.Validation;

namespace VW.Pedidos.Configuration.FluentValidation
{
    internal static class FluentValidationConfiguration
    {
        internal static void AddFluentValidatorInjection(this IServiceCollection services)
        {
            services
                .RegisterCommandRequestContracts()
                .RegisterQueryRequestContracts();

        }

        private static IServiceCollection RegisterCommandRequestContracts(this IServiceCollection services)
        {
            services.AddScoped<IValidator<InsertOrderCommandRequest>, InsertOrderCommandRequestValidator>();
            services.AddScoped<IValidator<UpdateOrderCommandRequest>, UpdateOrderCommandRequestValidator>();
            services.AddScoped<IValidator<DeleteOrderCommandRequest>, DeleteOrderCommandRequestValidator>();

            return services;
        }

        private static IServiceCollection RegisterQueryRequestContracts(this IServiceCollection services)
        {
            services.AddScoped<IValidator<GetOrderQueryRequest>, GetOrderQueryRequestValidator>();
            
            return services;
        }
    }
}