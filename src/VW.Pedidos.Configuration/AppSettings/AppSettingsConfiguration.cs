using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace VW.Pedidos.Configuration.AppSettings
{
    internal static class AppSettingsConfiguration
    {
        internal static TOptions AddAppSettingsInjection<TOptions>(this IServiceCollection services) where TOptions : class
        {
            var environment = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") ?? "Production";

            var configurationBuilder = new ConfigurationBuilder()
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
                .AddJsonFile($"appsettings.{environment}.json", optional: true, reloadOnChange: true)
                .AddEnvironmentVariables();

            IConfiguration configuration = configurationBuilder.Build();

            var appSettings = configuration
                    .Get<TOptions>() ?? throw new NullReferenceException("Appsettings is not loaded.");

            services.AddSingleton(appSettings);

            return appSettings;
        }
    }
}