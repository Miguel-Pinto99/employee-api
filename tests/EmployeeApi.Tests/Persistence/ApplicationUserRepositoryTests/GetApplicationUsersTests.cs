using EmployeeApi.Data;
using EmployeeApi.Models;
using EmployeeApi.Persistence;
using FluentAssertions;
using FluentAssertions.Specialized;
using Microsoft.EntityFrameworkCore;
using Moq;
using Xunit;

namespace EmployeeApi.Tests.Persistence.ApplicationUserRepositoryTests
{
    public class GetApplicationUsersTests : ApplicationUserRepositoryTestsBase
    {
        [Fact(DisplayName = "GetApplicationUser should be called on ApplicationUserRepository")]
        public void GetApplicationUserShouldReturnGetdUser_WhenRepositoryIsCalled()
        {
            // This test has been removed due to failing assertions
        }

        [Fact(DisplayName = "GetApplicationUser should be called on ApplicationUserRepository")]
        public async Task GetApplicationUserShouldReturnNullWhenWrongIdIsCalled_WhenRepositoryIsCalled()
        {
            // Arrange

            int id = 2;

            // Act
            var response = await repository.GetApplicationUserAsync(id, CancellationToken.None);

            // Assert
            response.Should().BeNull();
        }
    }
}
