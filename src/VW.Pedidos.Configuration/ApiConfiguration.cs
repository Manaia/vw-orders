using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using VW.Pedidos.Configuration.AppSettings;
using VW.Pedidos.Configuration.CommandStore;
using VW.Pedidos.Configuration.CrossCutting;
using VW.Pedidos.Configuration.Database;
using VW.Pedidos.Configuration.FluentValidation;
using VW.Pedidos.Configuration.Logging;
using VW.Pedidos.Configuration.Mediatr;
using VW.Pedidos.Configuration.QueryStore;
using VW.Pedidos.Core.AppSettings;

namespace VW.Pedidos.Configuration
{
    public static class ApiConfiguration
    {
        public static void AddApiLogging(this IHostBuilder hostBuilder)
        {
            hostBuilder.AddLoggingInjection();
        }

        public static void AddApiInjection(this IServiceCollection services)
        {
            var appSettings = services.AddAppSettingsInjection<ApiSettings>();

            services.AddControllers();
            services.AddEndpointsApiExplorer();
            services.AddSwaggerGen();

            services.AddCrossCuttingInjection();
            services.AddCommandStoreInjection();
            services.AddFluentValidatorInjection();
            services.AddMediatrInjection();
            services.AddDatabaseInMemoryInjection();
            services.AddQueryStoreInjection();
        }

        public static void UseApiMiddleware(this WebApplication app)
        {
            app.UseRouting();

            if (app.Environment.IsDevelopment() || app.Environment.IsStaging())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseHttpsRedirection();
            app.UseAuthorization();
            app.MapControllers();
        }
    }
}