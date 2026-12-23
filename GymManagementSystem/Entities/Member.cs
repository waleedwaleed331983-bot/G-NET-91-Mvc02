namespace GymManagementSystem.Entities
{
    public class Member: Person
    {
        public string? Photo { get; set; }
        public DateOnly JoinDate { get; set; } = default!;
        public ICollection<MemberShip> MemberShips { get; set; } = new HashSet<MemberShip>(); 
    }
}
