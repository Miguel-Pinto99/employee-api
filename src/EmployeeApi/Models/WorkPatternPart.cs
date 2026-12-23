using System.Text.Json.Serialization;

namespace EmployeeApi.Models
{
    public class WorkPatternPart
    {
        public Guid Id { get; set; }

        // Without this, a request that leaves out the day would be saved as Sunday (0).
        [JsonRequired]
        public DayOfWeek Day { get; set; }

        public TimeSpan StartTime { get; set; }

        public TimeSpan EndTime { get; set; }
    }
}
