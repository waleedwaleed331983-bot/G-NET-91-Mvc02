using System.ComponentModel.DataAnnotations;

namespace GymManagementSystem.ViewModels.Session
{
    public class UpdateSessionViewModel
    {
        public int Id { get; set; }
        [Required]
        public string Description { get; set; } = default!;

        [Required]
        public int TrainerId { get; set; }

        [Required]
        public DateTime StartDate { get; set; }


        [Required]
        public DateTime EndDate { get; set; }
    }
}
