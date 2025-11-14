using FluentValidation;
using Microsoft.AspNetCore.Diagnostics;
using VW.Pedidos.Contract.Exceptions;
using VW.Pedidos.Language;

namespace VW.Pedidos.Api.Diagnostic
{
    public sealed class ValidationExceptionHandler : IExceptionHandler
    {
        private readonly ILogger<ValidationExceptionHandler> _logger;

        public ValidationExceptionHandler(ILogger<ValidationExceptionHandler> logger)
        {
            _logger = logger;
        }

        public async ValueTask<bool> TryHandleAsync(
            HttpContext httpContext,
            Exception exception,
            CancellationToken cancellationToken)
        {
            if (exception is not ValidationException badRequestException)
            {
                return false;
            }

            _logger.LogError(
                badRequestException,
                string.Format(BusinessErrors.ExceptionIsThrown, badRequestException.Message)
            );

            var errors = badRequestException.Errors.Select(err => new ErrorProperty(err.PropertyName, err.ErrorMessage));

            var errorResponse = new ErrorResponse(StatusCodes.Status400BadRequest.ToString(), BusinessErrors.ValidationErrorIsThrown, errors);

            httpContext.Response.StatusCode = StatusCodes.Status400BadRequest;

            await httpContext.Response
                .WriteAsJsonAsync(errorResponse, cancellationToken);

            return true;
        }
    }
}