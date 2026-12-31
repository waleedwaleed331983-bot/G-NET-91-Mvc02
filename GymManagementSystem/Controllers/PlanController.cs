using GymManagementSystem.Contexts;
using GymManagementSystem.Entities;
using GymManagementSystem.Repositories.Classes;
using GymManagementSystem.Repositories.Interfaces;
using GymManagementSystem.Services.Interfaces;
using GymManagementSystem.ViewModels.Plan;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GymManagementSystem.Controllers
{
    public class PlanController : Controller
    {
        private IPlanService _planService;

        public PlanController(IPlanService planService)
        {
            _planService = planService;
        }

        public async Task<IActionResult> Index(CancellationToken ct)
        {
            var plans = await _planService.GetAllAsync(ct);
            return View(plans);
        }


        [HttpGet]
        public async Task<IActionResult> Edit([FromRoute] int id, CancellationToken ct)
        {
            if (id <= 0)
            {
                TempData["ErrorMessage"] = "Plan is not found.";
                return RedirectToAction(nameof(Index));
            }

            var updatedPlan = await _planService.GetPlanToUpdateAsync(id, ct);
            if(updatedPlan is null)
            {
                TempData["ErrorMessage"] = "Plan is not found.";
                return RedirectToAction(nameof(Index));
            }
            return View(updatedPlan);
        }

        [HttpPost]
        public async Task<IActionResult> Edit([FromRoute] int id, PlanUpdatedViewModel updatedPlan, CancellationToken ct)
        {
            if (!ModelState.IsValid)
            {
                return View(updatedPlan);
            }

            var isUpdated = await _planService.UpdatePlanAsync(id, updatedPlan, ct);

            if(!isUpdated)
            {
                TempData["ErrorMessage"] = "Plan is not updated.";
                return RedirectToAction(nameof(Index));
            }
            else
            {
                TempData["SuccessMessage"] = "Plan is updated successfully.";
                return RedirectToAction(nameof(Index));
            }

        }
        [HttpPost]
        public async Task<IActionResult> ToggleStatus([FromRoute] int id, CancellationToken cancellationToken)
        {
            var res = await _planService.ToggleStatus(id, cancellationToken);
            if (res)
            {
                TempData["Success Message"] = "Plan status is toggled successfully.";
            }
            else
            {
                TempData["Error Message"] = "Plan status is not toggled.";
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
