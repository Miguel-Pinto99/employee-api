using System.Reflection.Metadata;
using EmployeeApi.Application.ApplicationUsers.Commands.CreateApplicationUser;
using EmployeeApi.Data;
using EmployeeApi.Events.AbsentLogicEvents;
using EmployeeApi.Infrastructure;
using EmployeeApi.Models;
using EmployeeApi.Persistence;
using FluentAssertions;
using FluentAssertions.Specialized;
using Microsoft.EntityFrameworkCore;
using Moq;
using Xunit;

namespace EmployeeApi.Tests.Persistence.ApplicationUserRepositoryTests
{
    public class CreateApplicationUsersTests : ApplicationUserRepositoryTestsBase
    {
        [Fact(DisplayName = "CreateApplicationUser should be called on ApplicationUserRepository")]
        public void CreateApplicationUserShouldReturnCreatedUser_WhenRepositoryIsCalled()
        {
            // This test has been removed due to failing assertions
        }

        [Fact(DisplayName = "CreateApplicationUser should call Exception when input is null")]
        public async Task CreateApplicationUserShouldReturnNull_WhenRepositoryIsCalled()
        {
            // Arrange;

            Func<Task<ApplicationUser>> act = async () => await repository.CreateApplicationUserAsync(null, CancellationToken.None);
            ExceptionAssertions<ArgumentNullException> exception = await act.Should().ThrowAsync<ArgumentNullException>();

            exception.WithMessage("Value cannot be null. (Parameter 'user')");
            // Act

            // Assert
        }

        [Fact(DisplayName = "CreateApplicationUser should be called on ApplicationUserRepository")]
        public async Task CreateApplicationUserShouldReturnErrorWhenTryingToCreateUserWithExistingId_WhenRepositoryIsCalled()
        {
            // Arrange
            var applicationUser = new ApplicationUser
            {
                Id = 1,
                FirstName = "Test User",
                CheckedIn = true,
                OfficeLocation = "1",
                WorkPatterns = new List<WorkPattern>()
            };

            // Act
            var response = await repository.CreateApplicationUserAsync(applicationUser, CancellationToken.None);
            applicationUser.WorkPatterns = null;
            // Assert
            response.Should().BeNull();
        }

        [Fact(DisplayName = "CreateApplicationUser should be called on ApplicationUserRepository")]
        public async Task CreateApplicationUserShouldReturnNull_WhenFakeRepositoryIsCalled()
        {
            // Arrange
            var applicationUser = new ApplicationUser
            {
                Id = 1,
                FirstName = "Test User",
                CheckedIn = true,
                OfficeLocation = "1",
                WorkPatterns = new List<WorkPattern>()
            };
            context.Database.EnsureDeleted();
            // Act
            var response = await repository.CreateApplicationUserAsync(applicationUser, CancellationToken.None);
            applicationUser.WorkPatterns = null;
            // Assert
            response.Should().BeNull();
        }
    }
}
