using System.Text.Json;
using EmployeeApi.Models;
using FluentAssertions;
using Xunit;

namespace EmployeeApi.Tests.Application.WorkPatterns
{
    public class WorkPatternPartTests
    {
        [Fact(DisplayName = "A part without a day should be rejected instead of becoming Sunday")]
        public void MissingDay_IsRejected()
        {
            var read = () => JsonSerializer.Deserialize<WorkPatternPart>("{}");

            read.Should().Throw<JsonException>();
        }
    }
}
