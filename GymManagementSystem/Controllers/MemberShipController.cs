using GymManagementSystem.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace GymManagementSystem.Controllers
{
    public class MemberShipController : Controller
    {
        private readonly IMemberShipService _memberShipService;

        public MemberShipController(IMemberShipService memberShipService)
        {
            _memberShipService = memberShipService;
        }

        public async Task<IActionResult> Index(CancellationToken ct = default)
        {
            var memberShips = await _memberShipService.GetAllMemberShipWithPlanAndMembers(ct);
            return View(memberShips);
        }
    }
}
