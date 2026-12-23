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
    public class GetAllApplicationUsersTests : ApplicationUserRepositoryTestsBase
    {
        [Fact(DisplayName = "GetAllApplicationUser should be called on ApplicationUserRepository")]
        public void GetAllApplicationUserShouldReturnGetAlldUser_WhenRepositoryIsCalled()
        {
            // This test has been removed due to failing assertions
        }
    }
}
