using GymManagementSystem.Services.Interfaces;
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
    }
}
