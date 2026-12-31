using GymManagementSystem.Entities;
using GymManagementSystem.Services.Classes;
using GymManagementSystem.Services.Interfaces;
using GymManagementSystem.ViewModels.Session;
using GymManagementSystem.ViewModels.Trainer;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace GymManagementSystem.Controllers
{
    public class SessionController : Controller
    {
        private readonly ISessionService _sessionService;
        private readonly ITrainerService trainerService;

        public SessionController(ISessionService sessionService, ITrainerService trainerService)
        {
            _sessionService = sessionService;
            this.trainerService = trainerService;
        }
        [HttpGet]
        public async Task<IActionResult> Index(CancellationToken ct = default)
        {
            var sessions = await _sessionService.GetAllSessions(ct);
            return View(sessions);
        }

        public async Task<IActionResult> Details ([FromRoute]int id, CancellationToken ct = default)
        {
            var session = await _sessionService.GetSessionWithTrainerById(id, ct);
            if (id <= 0)
            {
                TempData["ErrorMessage"] = "Can not get this session id.";
                return RedirectToAction(nameof(Index));
            }
            return View(session);
        }
        [HttpGet]
        public async Task<IActionResult> Create(CancellationToken ct = default)
        {
            await LoadTrainers(ct);
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateSessionViewModel createSessionViewModel, CancellationToken ct = default)
        {
            var sessionCreated = await _sessionService.CreateSessionAsync(createSessionViewModel, ct);
            if (sessionCreated)
            {
                TempData["SuccessMessage"] = "Session is created successfully.";
                return RedirectToAction(nameof(Index));
            }
            else
            {
                TempData["ErrorMessage"] = "Session is failed to create.";
                return View(createSessionViewModel);
            }
        }


        [HttpGet]
        public async Task<IActionResult> Edit([FromRoute] int id, CancellationToken ct = default)
        {
            await LoadTrainers(ct);
            var session = await _sessionService.GetSessionToUpdate(id, ct);
            if (session is null)
            {
                TempData["ErrorMessage"] = "Session is not found";
                return RedirectToAction(nameof(Index));
            }
            return View(session);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit([FromRoute] int id, UpdateSessionViewModel model, CancellationToken ct = default)
        {
            if (!ModelState.IsValid)
                return View(model);
            var session = await _sessionService.UpdateSessionAsync(id, model, ct);
            if (!session)
            {
                ModelState.AddModelError("Error", "Failed to update.");
                return View(model);
            }
            else
            {
                TempData["SuccessMessage"] = "Session updated successfully.";
                return RedirectToAction(nameof(Index));
            }
        }

        [HttpGet]
        public async Task<IActionResult> Delete(int id, CancellationToken ct = default)
        {
            var session = await _sessionService.GetSessionWithTrainerById(id, ct);
            if (session is null)
            {
                TempData["ErrorMessage"] = "Can not get this session";
                return RedirectToAction(nameof(Index));
            }
            return View(session);
        }


        [HttpPost]
        [ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirm(int id, CancellationToken ct = default)
        {
            if (id <= 0)
            {
                TempData["ErrorMessage"] = "Invalid session id";
                return RedirectToAction(nameof(Index));
            }

            var session = await _sessionService.RemoveAsync(id, ct);
            if (session)
            {
                TempData["SuccessMessage"] = "Session deleted successfully.";
                return RedirectToAction(nameof(Index));
            }
            else
            {
                TempData["ErrorMessage"] = "Can not delete this session";
                return RedirectToAction(nameof(Index));
            }
        }



        // Method ( Not Action )
        private async Task LoadTrainers(CancellationToken ct = default)
        {
            var trainers = await trainerService.GetAllTrainersAsync(ct);
            ViewBag.Trainers = new SelectList(trainers, "Id", "Name");
        }
    }
}
