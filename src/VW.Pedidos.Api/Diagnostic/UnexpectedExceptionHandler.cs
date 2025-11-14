using Microsoft.AspNetCore.Diagnostics;
using VW.Pedidos.Contract.Exceptions;
using VW.Pedidos.Language;

namespace VW.Pedidos.Api.Diagnostic
{
    public sealed class UnexpectedExceptionHandler : IExceptionHandler
    {
        private readonly ILogger<UnexpectedExceptionHandler> _logger;

        public UnexpectedExceptionHandler(ILogger<UnexpectedExceptionHandler> logger)
        {
            _logger = logger;
        }

        public async ValueTask<bool> TryHandleAsync(
            HttpContext httpContext,
            Exception exception,
            CancellationToken cancellationToken)
        {
            _logger.LogError(
                exception,
                string.Format(BusinessErrors.ExceptionIsThrown, exception.Message)
            );

            var errorResponse = new ErrorResponse(StatusCodes.Status500InternalServerError.ToString(), exception.Message);

            httpContext.Response.StatusCode = StatusCodes.Status500InternalServerError;

            await httpContext.Response
                .WriteAsJsonAsync(errorResponse, cancellationToken);

            return true;
        }
    }
}