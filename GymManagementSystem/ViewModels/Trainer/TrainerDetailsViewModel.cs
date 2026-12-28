namespace GymManagementSystem.ViewModels.Trainer
{
    public class TrainerDetailsViewModel: TrainerViewModel
    {
        public string DOB { get; set; } = default!;
        public DateTime HireDate { get; set; } = default;
        public int SessionId  { get; set; } = default!;
        public string SessionStatus { get; set; } = default!;
    }
}
