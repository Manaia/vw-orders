using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.Extensions.Logging;
using Moq;
using VW.Pedidos.Api.Diagnostic;

namespace VW.Pedidos.UnitTests.Infrastructure.Web.Api.Diagnostic
{
    public sealed class UnexpectedExceptionHandlerUnitTests
    {
        [Fact]
        public async Task TryHandleAsync_ShouldHandleAnyExceptionAndReturnTrue()
        {
            // Arrange
            var loggerMock = new Mock<ILogger<UnexpectedExceptionHandler>>();
            var handler = new UnexpectedExceptionHandler(loggerMock.Object);

            var httpContext = CreateHttpContextWithResponseBody();
            var exception = new Exception("Unexpected error");

            // Act
            var result = await handler.TryHandleAsync(httpContext, exception, CancellationToken.None);

            // Assert
            Assert.True(result);
            Assert.Equal(StatusCodes.Status500InternalServerError, httpContext.Response.StatusCode);
        }

        private static HttpContext CreateHttpContextWithResponseBody()
        {
            var context = new DefaultHttpContext();
            context.Features.Set<IHttpResponseBodyFeature>(new StreamResponseBodyFeature(new MemoryStream()));
            return context;
        }
    }
}