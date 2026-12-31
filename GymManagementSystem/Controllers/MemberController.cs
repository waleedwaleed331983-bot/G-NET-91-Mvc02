using GymManagementSystem.Services.Interfaces;
using GymManagementSystem.ViewModels.Member;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Infrastructure;

namespace GymManagementSystem.Controllers
{
    public class MemberController : Controller
    {
        private readonly IMemberService _memberService;

        public MemberController(IMemberService memberService)
        {
            _memberService = memberService;
        }
        public async Task<IActionResult> Index(CancellationToken ct)
        {
            var membersViewModels = await _memberService.GetAllMembersAsync(ct);
            return View(membersViewModels);
        }

        [HttpGet]
        public async Task<IActionResult> Details(int id, CancellationToken ct)
        {
            var memberDetailsViewModel = await _memberService.GetMemberDetailsByIdAsync(id, ct);
            if (memberDetailsViewModel == null)
            {
                TempData["ErrorMessage"] = "Can not get this member details .";
                return RedirectToAction(nameof(Index));
            }
            return View(memberDetailsViewModel);
        }
        [HttpGet]
        public async Task<IActionResult> Create(CancellationToken ct = default)
        {
            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateMemberViewModel viewModel, CancellationToken ct = default)
        {
            var memberCreated = await _memberService.CreateMemberAsync(viewModel, ct);
            if (memberCreated)
            {
                TempData["SuccessMessage"] = "Member is created successfully.";
                return RedirectToAction(nameof(Index));
            }
            else
            {
                TempData["ErrorMessage"] = "Member is failed to create.";
                return View(viewModel);
            }
        }
        [HttpGet]
        public async Task<IActionResult> Edit(int id, CancellationToken ct = default)
        {

            var member = await _memberService.GetMemberToUpdate(id, ct);
            if(member is null)
            {
                TempData["ErrorMessage"] = "Member is not found";
                return RedirectToAction(nameof(Index));
            }
            return View(member);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit([FromRoute]int id, UpdateMemberViewModel model, CancellationToken ct = default)
        {
            if (!ModelState.IsValid)
                return View(model);
            var member = await _memberService.UpdateMemberAsync(id, model, ct);
            if (!member)
            {
                ModelState.AddModelError("Error", "Failed to update.");
                return View(model);
            }
            TempData["SuccessMessage"] = "Member updated successfully.";
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Delete(int id, CancellationToken ct = default)
        {
            var member = await _memberService.GetMemberDetailsByIdAsync(id, ct);
            if (member is null)
            {
                TempData["ErrorMessage"] = "Can not get this member.";
                return RedirectToAction(nameof(Index));
            }
            return View(member);
        }

        [HttpPost]
        [ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirm(int id, CancellationToken ct = default)
        {
            if(id <= 0)
            {
                TempData["ErrorMessage"] = "Invalid member id";
                return RedirectToAction(nameof(Index));
            }
            var member = await _memberService.RemoveAsync(id, ct);

            if (member)
            {
                TempData["SuccessMessage"] = "Member deleted successfully.";
                return RedirectToAction(nameof(Index));
            }
            else
            {
                TempData["ErrorMessage"] = "Can not delete this member";
                return RedirectToAction(nameof(Index));
            }
        }
    }
}
