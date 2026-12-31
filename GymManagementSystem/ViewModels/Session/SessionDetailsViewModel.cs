namespace GymManagementSystem.ViewModels.Session
{
    public class SessionDetailsViewModel
    {
        public int Id { get; set; }
        public string Name { get; set; } = default!;
        public TimeOnly StartTime { get; set; }
        public TimeOnly EndTime { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public int Capacity { get; set; }
        public string TrainerName { get; set; } = default!;
        public string Status => StartDate > DateTime.Now ? "Upcoming" : EndDate < DateTime.Now ? "Completed" : "Ongoing";

        public string Duration { get
            {
                var d = EndDate - StartDate;
                return $"{(int)d.TotalHours}h {d.Minutes:00}m";
            } }
        public string TimeRangeDisplay => $"{StartDate:hh:mm tt} - {EndDate:hh:mm tt}";

    }
}
