using GymManagementSystem.Entities.Enums;

namespace GymManagementSystem.Entities
{
    public class Trainer: Person
    {
        public DateTime HireDate { get; set; } = default!;
        public Specialties Specialties { get; set; } = default!;
        public ICollection<Session> Sessions { get; set; } = new HashSet<Session>();
    }
}
