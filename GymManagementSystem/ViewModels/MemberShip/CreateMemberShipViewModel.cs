using System.ComponentModel.DataAnnotations;

namespace GymManagementSystem.ViewModels.MemberShip
{
    public class CreateMemberShipViewModel
    {
        [Required(ErrorMessage = "Please, choose a plan.")]
        [Display(Name = "Plan")]
        public int PlanId { get; set; }
        [Required(ErrorMessage = "Please, choose a member.")]
        [Display(Name = "Member")]
        public int MemberId { get; set; }
        [DataType(DataType.DateTime)]
        [Display(Name = "Start Date")]
        public DateTime? StartDate { get; set; }
    }
}
