using System.Globalization;

namespace employee_front_end.Model
{
    public class TodayAbsent
    {
        // Each property holds one line per absence.
        public string? From { get; set; }
        public string? Till { get; set; }
        public string? Reason { get; set; }

        public bool Covers(TimeSpan time)
        {
            if (From is null || Till is null)
            {
                return false;
            }

            return From.Split(Environment.NewLine)
                .Zip(Till.Split(Environment.NewLine))
                .Any(x => TimeSpan.TryParse(x.First, CultureInfo.InvariantCulture, out var from)
                    && TimeSpan.TryParse(x.Second, CultureInfo.InvariantCulture, out var till)
                    && time > from && time < till);
        }
    }
}
