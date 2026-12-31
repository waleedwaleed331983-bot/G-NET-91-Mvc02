using GymManagementSystem.Services.Interfaces;
using GymManagementSystem.ViewModels.MemberShip;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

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
        [HttpGet]
        public async Task<IActionResult> Create(CancellationToken ct = default)
        {
            ViewBag.Members = new SelectList(await _memberShipService.GetMembersForDropDownAsync(ct), "Id", "Name");

            ViewBag.Plans = new SelectList(await _memberShipService.GetPlansForDropDownAsync(ct),"Id", "Name");

            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateMemberShipViewModel model, CancellationToken ct = default)
        {
            if (ModelState.IsValid) {
                var res = await _memberShipService.CreateMemberShipAsync(model, ct);
                if (res)
                {
                    TempData["SuccessMessage"] = "Membership is created successfully.";
                    return RedirectToAction(nameof(Index));
                }
                ModelState.AddModelError(string.Empty, "Can't create this membership.");
            }

            ViewBag.Members = new SelectList(await _memberShipService.GetMembersForDropDownAsync(ct), "Id", "Name");

            ViewBag.Plans = new SelectList(await _memberShipService.GetPlansForDropDownAsync(ct), "Id", "Name");

            return View(model);
        }


        [HttpPost]
        public async Task<IActionResult> Cancel(int memberId, CancellationToken ct = default)
        {
            var res = await _memberShipService.CancelMemberShipAsync(memberId, ct);
            if (res)
                TempData["SuccessMessage"] = "MemberShip is canceled successfully.";
            else
                TempData["ErrorMessage"] = "Failed to cancel this Member Ship.";

            return RedirectToAction(nameof(Index));
        }



    }
}
