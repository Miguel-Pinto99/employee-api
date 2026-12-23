namespace employee_front_end.Model
{
    public class State
    {
        public int StateInt { get; }
        public string Name { get; }
        public string Initials { get; }
        public string Colour { get; }
        public string StateDescription { get; }

        private State(int stateInt, string name, string description, string colour)
        {
            StateInt = stateInt;
            Name = name;
            Initials = InitialsOf(name);
            StateDescription = description;
            Colour = colour;
        }

        public static State FromUser(ApplicationUser user, DateTime now)
        {
            var name = user.PersonalInfo.Name;

            if (user.Checked_In)
            {
                return new State(0, name, "Checked in", "#20CB15");
            }

            if (user.TodayShift.From is not null)
            {
                if (user.ScheduleWorkNow)
                {
                    return new State(1, name, "Scheduled to work today, not checked in", "#FF7657");
                }

                if (user.TodayAbsent.Covers(now.TimeOfDay))
                {
                    return new State(4, name, "Scheduled to be absent because " + user.TodayAbsent.Reason, "#E5C215");
                }
            }

            return new State(5, name, "Not scheduled to work", "#5193E8");
        }

        private static string InitialsOf(string name)
        {
            var words = name.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            return words.Length switch
            {
                0 => "",
                1 => words[0][..Math.Min(2, words[0].Length)],
                _ => $"{words[0][0]}{words[^1][0]}"
            };
        }
    }
}
