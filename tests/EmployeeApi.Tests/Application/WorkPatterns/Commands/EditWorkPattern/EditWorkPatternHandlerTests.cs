using EmployeeApi.Application.Absents.Commands.EditAbsent;
using EmployeeApi.Application.ApplicationUsers.Queries.GetApplicationUser;
using EmployeeApi.Application.WorkPatterns.Commands.CreateWorkPattern;
using EmployeeApi.Application.WorkPatterns.Commands.EditWorkPattern;
using EmployeeApi.Events.UnsEvents;
using EmployeeApi.Events.UnsLogicEvents;
using EmployeeApi.Infrastructure;
using EmployeeApi.Persistence;
using FluentAssertions;
using FluentAssertions.Specialized;
using MediatR;
using Moq;
using Xunit;

namespace EmployeeApi.Tests.Application.WorkPatterns.Commands.EditWorkPattern
{
    public class EditWorkPatternHandlerTests
    {
        private readonly Mock<IWorkPatternRepository> _workPatternRepositoryMock;
        private readonly Mock<IMediator> _mediatorMock;
        private readonly EditWorkPatternHandler _handler;

        public EditWorkPatternHandlerTests()
        {
            _workPatternRepositoryMock = new Mock<IWorkPatternRepository>(MockBehavior.Strict);
            _mediatorMock = new Mock<IMediator>(MockBehavior.Strict);
            _handler = new EditWorkPatternHandler(_workPatternRepositoryMock.Object, _mediatorMock.Object);
        }

        [Fact(DisplayName = "Handle should throw ArgumentNullException when command is not set")]
        public async Task HandleShouldThrowArgumentNullException_WhenCommandIsNotSet()
        {
            // Arrange

            Func<Task<EditWorkPatternResponse>> act = async () => await _handler.Handle(null, CancellationToken.None);
            ExceptionAssertions<ArgumentNullException> exception = await act.Should().ThrowAsync<ArgumentNullException>();

            exception.WithMessage("Value cannot be null. (Parameter 'command')");
            // Act

            // Assert
        }

        [Fact(DisplayName = "Handle should call UpdateWorkPatternAsync on WorkPatternRepository")]
        public async Task HandleShouldCallEditWorkPatternAsyncOnWorkPatternRepository_WhenCommandIsSet()
        {
            // Arrange

            var workPattern = new EmployeeApi.Models.WorkPattern
            {
                UserId = 1,
                Id = new Guid(),
                StartDate = new DateTime(2022, 1, 1, 0, 0, 0),
                EndDate = new DateTime(2023, 1, 1, 0, 0, 0),

            };

            _workPatternRepositoryMock
                .Setup(x => x.UpdateWorkPatternAsync(It.IsAny<EmployeeApi.Models.WorkPattern>(), CancellationToken.None))
                .ReturnsAsync(workPattern);

            _mediatorMock.Setup(x => x.Publish(It.IsAny<EditWorkPatternLogicEvent>(), CancellationToken.None))
                .Returns(Task.CompletedTask);

            var command = new EditWorkPatternCommand(new Guid(), new EditWorkPatternCommandBody
            {
                StartDate = new DateTime(2022, 1, 1, 0, 0, 0),
                EndDate = new DateTime(2023, 1, 1, 0, 0, 0),
                Parts = new List<EmployeeApi.Models.WorkPatternPart>()
            });

            // Act
            EditWorkPatternResponse response = await _handler.Handle(command, CancellationToken.None);

            // Assert
            response.Should().NotBeNull();
            response.WorkPattern.Should().NotBeNull();

            _mediatorMock
                .Verify(x => x.Publish(It.IsAny<EditWorkPatternLogicEvent>(), CancellationToken.None), Times.Once);
            _workPatternRepositoryMock
                .Verify(x => x.UpdateWorkPatternAsync(It.IsAny<EmployeeApi.Models.WorkPattern>(), CancellationToken.None), Times.Once);
        }
    }
}
