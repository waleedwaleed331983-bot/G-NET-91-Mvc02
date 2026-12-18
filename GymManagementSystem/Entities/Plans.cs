using System.ComponentModel.DataAnnotations;

namespace GymManagementSystem.Entities
{
    public class Plans: BaseEntity
    {
        public string Name { get; set; } = default!;

        public decimal Price { get; set; } = default!;

        public string Description { get; set; } = default!;

        public int DurationDays { get; set; } = default!;
        public bool IsActive { get; set; } = default!;
        public ICollection<MemberShips> MemberShips { get; set; } = new HashSet<MemberShips>();
    }
}
