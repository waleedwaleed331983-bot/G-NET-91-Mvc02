using GymManagementSystem.Entities.Enums;

namespace GymManagementSystem.Entities
{
    public class Trainers: Person
    {
        public DateTime HireDate { get; set; } = default!;
        public Specialties Specialties { get; set; } = default!;
        public ICollection<Sessions> Sessions { get; set; } = new HashSet<Sessions>();
    }
}
