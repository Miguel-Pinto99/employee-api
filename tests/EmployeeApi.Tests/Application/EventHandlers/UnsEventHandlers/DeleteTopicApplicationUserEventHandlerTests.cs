using EmployeeApi.Application.EventHandlers.UnsEventHandlers;
using EmployeeApi.Events.UnsEvents;
using EmployeeApi.Infrastructure;
using EmployeeApi.Models;
using EmployeeApi.Timers;
using FluentAssertions;
using FluentAssertions.Specialized;
using MediatR;
using Moq;
using Xunit;

namespace EmployeeApi.Tests.Application.EventHandlers.UnsEventHandlers
{
    public class DeleteTopicApplicationUserEventHandlerTests
    {
        private readonly Mock<IUnsService> _unsServiceMock;
        private readonly Mock<ITimerService> _timerServiceMock;
        private readonly Mock<IMediator> _mediatorMock;
        private readonly DeleteTopicApplicationUserEventHandler _handler;

        public DeleteTopicApplicationUserEventHandlerTests()
        {
            _unsServiceMock = new Mock<IUnsService>(MockBehavior.Strict);
            _handler = new DeleteTopicApplicationUserEventHandler(_unsServiceMock.Object);
        }

        [Fact(DisplayName = "Handle should throw ArgumentNullException when command is not set")]
        public async Task HandleShouldThrowArgumentNullException_WhenCommandIsNotSet()
        {
            //Arrange

            Func<Task> act = async () => await _handler.Handle(null, CancellationToken.None);
            ExceptionAssertions<ArgumentNullException> exception = await act.Should().ThrowAsync<ArgumentNullException>();

            exception.WithMessage("Value cannot be null. (Parameter 'notification')");
            //Act

            //Assert
        }

        [Fact(DisplayName = "Handle should call PublishWorkPatternEventAsync on ApplicationUserRepository")]
        public async Task HandleShouldCallPublishWorkPatternEventAsyncOnApplicationUserRepository_WhenCommandIsSet()
        {
            // Arrange

            var listWorkPatternParts = new List<WorkPatternPart>
            {
                new WorkPatternPart
                {
                    StartTime = TimeSpan.FromHours(1),
                    EndTime  = TimeSpan.FromHours(3),
                    Day = 0
                },
            };

            var listWorkPatterns = new List<WorkPattern>
            {
                new WorkPattern
                {
                    UserId = 1,
                    Id = new Guid(),
                    StartDate = new DateTime(2022,1,1,0,0,0),
                    EndDate = new DateTime(2022,1,1,0,0,0),
                    Parts = listWorkPatternParts
                },
            };

            var applicationUser = new EmployeeApi.Models.ApplicationUser
            {
                Id = 1,
                FirstName = "Test User",
                CheckedIn = true,
                OfficeLocation = "1",
                WorkPatterns = listWorkPatterns
            };

            _unsServiceMock.Setup(x => x.DeleteTopicApplicationUserAsync(It.IsAny<Models.ApplicationUser>(), CancellationToken.None))
                .Returns(Task.CompletedTask);

            var command = new DeleteTopicApplicationUserEvent(applicationUser);

            // Act
            await _handler.Handle(command, CancellationToken.None);

            // Assert
            _unsServiceMock
                .Verify(x => x.DeleteTopicApplicationUserAsync(It.IsAny<EmployeeApi.Models.ApplicationUser>(), CancellationToken.None), Times.Once);
        }
    }

}
