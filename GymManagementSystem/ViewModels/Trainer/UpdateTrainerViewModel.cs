using System.ComponentModel.DataAnnotations;

namespace GymManagementSystem.ViewModels.Trainer
{
    public class UpdateTrainerViewModel
    {
        public string Name { get; set; } = default!;
        public string Email { get; set; } = default!;
        public string Phone { get; set; } = default!;
        public string Specialities { get; set; } = default!;
        public string BuildingNumber { get; set; } = default!;
        public string Street { get; set; } = default!;
        public string City { get; set; } = default!;
    }
}
