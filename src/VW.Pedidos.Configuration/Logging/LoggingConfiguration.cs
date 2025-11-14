using Microsoft.Extensions.Hosting;
using Serilog;

namespace VW.Pedidos.Configuration.Logging
{
    internal static class LoggingConfiguration
    {
        internal static IHostBuilder AddLoggingInjection(this IHostBuilder hostBuilder)
        {
            hostBuilder.UseSerilog((context, loggerConfig) =>
            {
                loggerConfig
                    .MinimumLevel.Information()
                    .Enrich.FromLogContext()
                    .WriteTo.Console();
            });

            return hostBuilder;
        }
    }
}