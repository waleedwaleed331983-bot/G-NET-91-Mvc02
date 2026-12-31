namespace GymManagementSystem.ViewModels.Session
{
    public class SessionViewModel
    {
        public int Id { get; set; }
        public string Name { get; set; } = default!;
        public string Description { get; set; } = default!;
        public string Capacity { get; set; } = default!;
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public string TrainerName { get; set; } = default!;
        public string Status => StartDate > DateTime.Now ? "Upcoming" : EndDate < DateTime.Now ? "Completed" : "Ongoing";
        public int TimeRangDisplay => Math.Max(0, (int)Math.Ceiling((EndDate - DateTime.Now).TotalDays));
    }
}
