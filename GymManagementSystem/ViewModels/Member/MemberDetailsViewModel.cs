    namespace GymManagementSystem.ViewModels.Member
{
    public class MemberDetailsViewModel: MemberViewModel
    {
        public string DOB { get; set; } = default!;
        public string Address { get; set; } = default!;
        public string? PlanName { get; set; }
        public string? MemberShipStatus { get; set; }
        public string? PlaMemberShipStartDate { get; set; }
        public string? PlaMemberShipEndDate { get; set; }
    }
}
