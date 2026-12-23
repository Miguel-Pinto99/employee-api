namespace employee_front_end.Model
{
    public class ApplicationUser
    {
        public string Id { get; set; } = "";
        public PersonalInfo PersonalInfo { get; set; } = new();
        public bool Checked_In { get; set; }
        public bool ScheduleWorkNow { get; set; }
        public TodayShift TodayShift { get; set; } = new();
        public TodayAbsent TodayAbsent { get; set; } = new();
    }
}
