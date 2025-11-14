using FluentValidation;
using FluentValidation.Results;
using MediatR;
using Moq;
using VW.Pedidos.Api.PipelineBehavior;

namespace VW.Pedidos.UnitTests.Infrastructure.Web.Api.PipelineBehavior
{
    public sealed class RequestValidationBehaviorUnitTests
    {
        public record TestRequest(string Name) : IRequest<string>;

        [Fact]
        public async Task Handle_ShouldCallNext_WhenNoValidatorsAreRegistered()
        {
            // Arrange
            var validators = Enumerable.Empty<IValidator<TestRequest>>();
            var behavior = new RequestValidationBehavior<TestRequest, string>(validators);

            var request = new TestRequest("Valid");
            var nextMock = new Mock<RequestHandlerDelegate<string>>();
            nextMock.Setup(next => next()).ReturnsAsync("OK");

            // Act
            var result = await behavior.Handle(request, nextMock.Object, CancellationToken.None);

            // Assert
            Assert.NotNull(result);
            Assert.Equal("OK", result);
            nextMock.Verify(next => next(), Times.Once);
        }

        [Fact]
        public async Task Handle_ShouldCallNext_WhenValidationIsSuccessful()
        {
            // Arrange
            var validatorMock = new Mock<IValidator<TestRequest>>();
            validatorMock
                .Setup(v => v.Validate(It.IsAny<ValidationContext<TestRequest>>()))
                .Returns(new ValidationResult());

            var validators = new List<IValidator<TestRequest>> { validatorMock.Object };

            var behavior = new RequestValidationBehavior<TestRequest, string>(validators);

            var request = new TestRequest("Valid");
            var nextMock = new Mock<RequestHandlerDelegate<string>>();
            nextMock.Setup(next => next()).ReturnsAsync("Success");

            // Act
            var result = await behavior.Handle(request, nextMock.Object, CancellationToken.None);

            // Assert
            Assert.Equal("Success", result);
            nextMock.Verify(next => next(), Times.Once);
        }

        [Fact]
        public async Task Handle_ShouldThrowValidationException_WhenValidationFails()
        {
            // Arrange
            var failures = new List<ValidationFailure>
            {
                new("Name", "Name is required")
            };

            var validatorMock = new Mock<IValidator<TestRequest>>();
            validatorMock
                .Setup(v => v.Validate(It.IsAny<ValidationContext<TestRequest>>()))
                .Returns(new ValidationResult(failures));

            var validators = new List<IValidator<TestRequest>> { validatorMock.Object };

            var behavior = new RequestValidationBehavior<TestRequest, string>(validators);

            var request = new TestRequest(string.Empty);

            var nextMock = new Mock<RequestHandlerDelegate<string>>();

            // Act
            Func<Task> act = async () =>
                await behavior.Handle(request, nextMock.Object, CancellationToken.None);

            // Assert
            await Assert.ThrowsAsync<ValidationException>(act);
            nextMock.Verify(next => next(), Times.Never);
        }
    }
}