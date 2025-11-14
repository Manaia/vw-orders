using System.Text.Json;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.Extensions.Logging;
using Moq;
using VW.Pedidos.Api.Diagnostic;
using VW.Pedidos.Contract.Exceptions;

namespace VW.Pedidos.UnitTests.Infrastructure.Web.Api.Diagnostic
{
    public sealed class BusinessExceptionHandlerUnitTests
    {
        [Fact]
        public async Task TryHandleAsync_ShouldReturnFalse_WhenExceptionIsNotBusinessException()
        {
            // Arrange
            var loggerMock = new Mock<ILogger<BusinessExceptionHandler>>();
            var handler = new BusinessExceptionHandler(loggerMock.Object);

            var httpContext = new DefaultHttpContext();
            var exception = new Exception("not business");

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
        public async Task TryHandleAsync_ShouldHandleBusinessExceptionAndReturnTrue()
        {
            // Arrange
            var loggerMock = new Mock<ILogger<BusinessExceptionHandler>>();
            var handler = new BusinessExceptionHandler(loggerMock.Object);

            var httpContext = CreateHttpContextWithResponseBody();

            var businessException = new BusinessException("Order not found");

            // Act
            var result = await handler.TryHandleAsync(httpContext, businessException, CancellationToken.None);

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