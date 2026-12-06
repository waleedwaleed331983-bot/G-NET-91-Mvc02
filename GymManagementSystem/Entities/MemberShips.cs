namespace GymManagementSystem.Entities
{
    public class MemberShips: BaseEntity
    {
        public DateTime StartDate { get; set; } = default!;
        public DateTime EndDate { get; set; } = default!;
        public Members Member { get; set; } = default!;
        public int MemberId { get; set; }
        public Plans Plan { get; set; } = default!;
        public int PlanId { get; set; }
        public string Status => StartDate > DateTime.Now ? "UpComing" : EndDate > DateTime.Now ? "Active" : "Expired";
    }
}
