namespace GymManagementSystem.Entities
{
    public class Sessions: BaseEntity
    {
        public string Description { get; set; } = default!;
        public int Capacity { get; set; } = default!;
        public DateTime StartDate { get; set; } = default!;
        public DateTime EndDate { get; set; } = default!;
        public Trainers Trainer { get; set; } = default!;
        public int TrainerId { get; set; }
    }
}
