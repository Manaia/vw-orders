using Microsoft.AspNetCore.Diagnostics;
using VW.Pedidos.Contract.Exceptions;
using VW.Pedidos.Language;

namespace VW.Pedidos.Api.Diagnostic
{
    public sealed class BusinessExceptionHandler : IExceptionHandler
    {
        private readonly ILogger<BusinessExceptionHandler> _logger;

        public BusinessExceptionHandler(ILogger<BusinessExceptionHandler> logger)
        {
            _logger = logger;
        }

        public async ValueTask<bool> TryHandleAsync(
            HttpContext httpContext,
            Exception exception,
            CancellationToken cancellationToken)
        {
            if (exception is not BusinessException businessException)
            {
                return false;
            }

            _logger.LogError(
                businessException,
                string.Format(BusinessErrors.ExceptionIsThrown, businessException.Message)
            );

            var errorResponse = new ErrorResponse(StatusCodes.Status400BadRequest.ToString(), businessException.Message);

            httpContext.Response.StatusCode = StatusCodes.Status400BadRequest;

            await httpContext.Response
                .WriteAsJsonAsync(errorResponse, cancellationToken);

            return true;
        }
    }
}