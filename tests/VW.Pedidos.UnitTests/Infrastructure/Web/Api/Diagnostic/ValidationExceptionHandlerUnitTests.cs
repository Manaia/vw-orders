using FluentValidation;
using FluentValidation.Results;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.Extensions.Logging;
using Moq;
using VW.Pedidos.Api.Diagnostic;

namespace VW.Pedidos.UnitTests.Infrastructure.Web.Api.Diagnostic
{
    public sealed class ValidationExceptionHandlerUnitTests
    {
        [Fact]
        public async Task TryHandleAsync_ShouldReturnFalse_WhenExceptionIsNotValidationException()
        {
            // Arrange
            var loggerMock = new Mock<ILogger<ValidationExceptionHandler>>();
            var handler = new ValidationExceptionHandler(loggerMock.Object);

            var httpContext = new DefaultHttpContext();
            var exception = new Exception("not validation");

            // Act
            var result = await handler.TryHandleAsync(httpContext, exception, CancellationToken.None);

            // Assert
            Assert.False(result);
            Assert.Equal(200, httpContext.Response.StatusCode); // Status não alterado
            loggerMock.Verify(
                x => x.Log(
                    It.IsAny<LogLevel>(),
                    It.IsAny<EventId>(),
                    It.IsAny<It.IsAnyType>(),
                    It.IsAny<Exception>(),
                    (Func<It.IsAnyType, Exception, string>)It.IsAny<object>()),
                Times.Never);
        }

        [Fact]
        public async Task TryHandleAsync_ShouldHandleValidationExceptionAndReturnTrue()
        {
            // Arrange
            var loggerMock = new Mock<ILogger<ValidationExceptionHandler>>();
            var handler = new ValidationExceptionHandler(loggerMock.Object);

            var httpContext = CreateHttpContextWithResponseBody();

            var failures = new[]
            {
                new ValidationFailure("ClientId", "ClientId is required"),
                new ValidationFailure("Weight", "Weight must be positive")
            };

            var validationException = new ValidationException(failures);

            // Act
            var result = await handler.TryHandleAsync(httpContext, validationException, CancellationToken.None);

            // Assert
            Assert.True(result);
            Assert.Equal(StatusCodes.Status400BadRequest, httpContext.Response.StatusCode);
        }

        private static HttpContext CreateHttpContextWithResponseBody()
        {
            var context = new DefaultHttpContext();
            context.Features.Set<IHttpResponseBodyFeature>(new StreamResponseBodyFeature(new MemoryStream()));
            return context;
        }
    }
}