using employee_api.Models;
using employee_api.Persistence;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace employee_api.Tests.Persistence
{
    public class EditsAreSavedTests : RepositoryTestsBase
    {
        [Fact]
        public async Task EditedAbsentIsStoredInTheDatabase()
        {
            var repository = new AbsentRepository(context);
            var absent = await repository.CreateAbsentAsync(new Absent { UserId = 1, Description = "old" }, CancellationToken.None);

            await repository.UpdateAbsentAsync(new Absent { Id = absent.Id, Description = "new" }, CancellationToken.None);
            context.ChangeTracker.Clear();

            (await context.Absent.SingleAsync()).Description.Should().Be("new");
        }

        [Fact]
        public async Task EditedWorkPatternReplacesTheStoredParts()
        {
            var repository = new WorkPatternRepository(context);
            var created = await repository.CreateWorkPatternAsync(
                new WorkPattern { UserId = 1, Parts = new() { new() { Day = DayOfWeek.Monday } } }, CancellationToken.None);
            var oldPartId = created.Parts![0].Id;
            context.ChangeTracker.Clear();

            // Sending the old part id back must not clash with the tracked entity.
            var edit = new WorkPattern { Id = created.Id, Parts = new() { new() { Id = oldPartId, Day = DayOfWeek.Friday } } };
            await repository.UpdateWorkPatternAsync(edit, CancellationToken.None);
            context.ChangeTracker.Clear();

            var stored = await repository.GetWorkPatternAsync(created.Id, CancellationToken.None);
            stored.Parts.Should().ContainSingle().Which.Day.Should().Be(DayOfWeek.Friday);
        }
    }
}
