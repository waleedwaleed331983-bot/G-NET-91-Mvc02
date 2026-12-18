using GymManagementSystem.Entities;
using System.ComponentModel.DataAnnotations;

namespace GymManagementSystem.ViewModels.Plan
{
    public class PlanViewModel
    {
        public int Id { get; set; }
        public string Name { get; set; } = default!;
        [Required(ErrorMessage = "Price is required.")]
        [Range(0.1, 10000, ErrorMessage = "Price must be between 0.1 and 10000.")]
        public decimal Price { get; set; } = default!;
        [Required(ErrorMessage = "Description is required.")]
        [StringLength(500, MinimumLength = 4, ErrorMessage = "Description must be between 4 and 500 characters.")]
        public string Description { get; set; } = default!;
        [Required(ErrorMessage = "Duration is required.")]
        [Range(1, 365, ErrorMessage = "Duration must be between 1 and 365 days.")]
        public int DurationDays { get; set; } = default!;
        public bool IsActive { get; set; } = default!;
        public ICollection<MemberShips> MemberShips { get; set; } = new HashSet<MemberShips>();
    }
}
