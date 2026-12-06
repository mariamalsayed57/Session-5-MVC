using GymManagementSystem.Services.Interfaces;
using GymManagementSystem.ViewModel.Trainer;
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

        public async Task<IActionResult> Index(CancellationToken ct)
        {
            var trainers = await _trainerService.GetAllTrainersAsync(ct);

            return View(trainers);
        }

        public async Task<IActionResult> Details(int id, CancellationToken ct)
        {
            var trainer = await _trainerService.GetTrainerDetailsAsync(id, ct);

            if (trainer is null)
            {
                TempData["ErrorMessage"] = "Trainer is not found";

                return RedirectToAction(nameof(Index));
            }

            return View(trainer);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View(new TrainerFormViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            TrainerFormViewModel model,
            CancellationToken ct)
        {
            if (!ModelState.IsValid)
                return View(model);

            await _trainerService.CreateTrainerAsync(model, ct);

            TempData["SuccessMessage"] = "Trainer created successfully";

            return RedirectToAction(nameof(Index));
        }
    }
}