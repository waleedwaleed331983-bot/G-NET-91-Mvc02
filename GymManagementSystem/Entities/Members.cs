namespace GymManagementSystem.Entities
{
    public class Members: Person
    {
        public string? Photo { get; set; }
        public DateOnly JoinDate { get; set; } = default!;
        public ICollection<MemberShips> MemberShips { get; set; } = new HashSet<MemberShips>(); 
    }
}
