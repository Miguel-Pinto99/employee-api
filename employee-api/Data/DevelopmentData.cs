using employee_api.Models;

namespace employee_api.Data
{
    /// <summary>
    /// Fictitious employees, so that a fresh development database has something to show.
    /// </summary>
    public static class DevelopmentData
    {
        public static void SeedIfEmpty(AppDbContext context)
        {
            if (context.Users.Any())
            {
                return;
            }

            context.Users.AddRange(
                Employee(1, "Alice Example", "Udenhout"),
                Employee(2, "Bob Example", "Udenhout"),
                Employee(3, "Carol Example", "Sittard"),
                Employee(4, "Dan Example", "Deurne"));
            context.SaveChanges();
        }

        private static ApplicationUser Employee(int id, string name, string officeLocation) => new()
        {
            Id = id,
            FirstName = name,
            OfficeLocation = officeLocation,
            Email = $"employee{id}@example.com",
            EmployeeNumber = $"TEST-{id:000}",
            SAMAcountName = $"test.user{id}",
            WorkPatterns = new List<WorkPattern>
            {
                new()
                {
                    StartDate = DateTime.UtcNow.Date,
                    EndDate = DateTime.UtcNow.Date.AddYears(1),
                    Parts = Enumerable.Range((int)DayOfWeek.Monday, 5)
                        .Select(day => new WorkPatternPart
                        {
                            Day = (DayOfWeek)day,
                            StartTime = TimeSpan.FromHours(8),
                            EndTime = TimeSpan.FromHours(17)
                        })
                        .ToList()
                }
            }
        };
    }
}
