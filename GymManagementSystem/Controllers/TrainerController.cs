using GymManagementSystem.Services.Classes;
using GymManagementSystem.Services.Interfaces;
using GymManagementSystem.ViewModels.Trainer;
using Microsoft.AspNetCore.Mvc;

namespace GymManagementSystem.Controllers
{
    public class TrainerController : Controller
    {
        private readonly ITrainerService _trainerService;

        public TrainerController(ITrainerService trainerService)
        {
            _trainerService = trainerService;
        }
        [HttpGet]
        public async Task<IActionResult> Index(CancellationToken ct = default)
        {
            var trainers = await _trainerService.GetAllTrainersAsync(ct);
            return View(trainers);
        }
        [HttpGet]
        public async Task<IActionResult> Details([FromRoute]int id , CancellationToken ct = default)
        {
            var trainer = await _trainerService.GetTrainerById(id, ct);
            if(id <= 0)
            {
                TempData["ErrorMessage"] = "Can not get this trainer id.";
                return RedirectToAction(nameof(Index));
            }
            return View(trainer);
        }

        [HttpGet]
        public async Task<IActionResult> Create(CancellationToken ct = default)
        {
            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateTrainerViewModel viewModel, CancellationToken ct = default)
        {
            var trainerCreated = await _trainerService.CreateTrainerAsync(viewModel, ct);
            if (trainerCreated)
            {
                TempData["SuccessMessage"] = "Trainer is created successfully.";
                return RedirectToAction(nameof(Index));
            }
            else
            {
                TempData["ErrorMessage"] = "Trainer is failed to create.";
                return View(viewModel);
            }
        }
        [HttpGet]
        public async Task<IActionResult> Edit(int id, CancellationToken ct = default)
        {
            var trainer = await _trainerService.GetTrainerToUpdate(id, ct);
            if (trainer is null)
            {
                TempData["ErrorMessage"] = "Trainer is not found";
                return RedirectToAction(nameof(Index));
            }
            return View(trainer);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit([FromRoute] int id, UpdateTrainerViewModel model, CancellationToken ct = default)
        {
            if (!ModelState.IsValid)
                return View(model);

            var trainer = await _trainerService.UpdateTrainerAsync(id, model, ct);
            if (!trainer)
            {
                ModelState.AddModelError("Error", "Failed to update.");
                return View(model);
            }
            else
            {
                TempData["SuccessMessage"] = "Trainer updated successfully.";
                return RedirectToAction(nameof(Index));
            }

        }
        [HttpGet]
        public async Task<IActionResult> Delete(int id, CancellationToken ct = default)
        {
            var trainer = await _trainerService.GetTrainerById(id, ct);
            if(trainer is null)
            {
                TempData["ErrorMessage"] = "Can not get this trainer";
                return RedirectToAction(nameof(Index));
            }
            return View(trainer);
        }
        [HttpPost]
        [ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirm(int id, CancellationToken ct = default)
        {
            if (id <= 0)
            {
                TempData["ErrorMessage"] = "Invalid trainer id";
                return RedirectToAction(nameof(Index));
            }

            var member = await _trainerService.RemoveAsync(id, ct);
            if(member)
            {
                TempData["SuccessMessage"] = "Trainer deleted successfully.";
                return RedirectToAction(nameof(Index));
            }
            else
            {
                TempData["ErrorMessage"] = "Can not delete this trainer";
                return RedirectToAction(nameof(Index));
            }
        }
    }
}
