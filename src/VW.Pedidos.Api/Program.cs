using MediatR;
using VW.Pedidos.Api.Diagnostic;
using VW.Pedidos.Api.PipelineBehavior;
using VW.Pedidos.Configuration;

var builder = WebApplication.CreateBuilder(args);

builder.Logging.ClearProviders();

builder.Host.AddApiLogging();

var services = builder.Services;

services.AddApiInjection();

services.AddTransient(typeof(IPipelineBehavior<,>), typeof(RequestValidationBehavior<,>));

services.AddExceptionHandler<ValidationExceptionHandler>();
services.AddExceptionHandler<BusinessExceptionHandler>();
services.AddExceptionHandler<UnexpectedExceptionHandler>();
services.AddProblemDetails();

var app = builder.Build();

app.UseExceptionHandler();
app.UseApiMiddleware();

app.Run();

public partial class Program
{ }