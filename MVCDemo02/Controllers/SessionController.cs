using GymManagement.ViewModels.SessionViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using MVCDemo03.Services.Interfaces;

namespace MVCDemo03.Controllers
{
    public class SessionController : Controller
    {
        private readonly ISessionServicess sessionServicess;
        private readonly ITrainerServicess trainerServicess;

        public SessionController(ISessionServicess sessionServicess, ITrainerServicess trainerServicess)
        {
            this.sessionServicess = sessionServicess;
            this.trainerServicess = trainerServicess;
        }
        public async Task<IActionResult> Index(CancellationToken ct)
        {
            var result = await sessionServicess.GetAllSessionAsync(ct);

            return View(result);
        }
        [HttpGet]
        public async Task<IActionResult> Create(CancellationToken ct)
        {
            var trainer = await trainerServicess.GetTrainersAsync(ct);
            ViewBag.Trainers = new SelectList(trainer, "Id", "Name");

            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Create(CreateSessionViewModel model, CancellationToken ct)
        {
            var trainers = await trainerServicess.GetTrainersAsync(ct);
            ViewBag.Trainers = new SelectList(trainers, "Id", "Name", model.TrainerId);
            if (!ModelState.IsValid)
                return View(model);
            var result = await sessionServicess.AddSessionAsync(model, ct);
            if (result != true)
            {
                ModelState.AddModelError(string.Empty, "Cannot Create This Session");
                return View(model);
            }
            TempData["SuccessMessage"] = "Session created successfully!";
            return RedirectToAction("Index");
        }
        [HttpGet]
        public async Task<IActionResult> Details(int id, CancellationToken ct)
        {
            var result = await sessionServicess.DetailsSession(id, ct);
            if (result is null)
            {
                TempData["ErrorMessage"] = "Session Is Not Found";
                return RedirectToAction("Index");
            }
            return View(result);

        }
        [HttpGet]
        public async Task<IActionResult> Edit(int id, CancellationToken ct)
        {
            var trainer = await trainerServicess.GetTrainersAsync(ct);
            ViewBag.Trainers = new SelectList(trainer, "Id", "Name");
            var session = await sessionServicess.UpdateSessionAsync(id, ct);
            if (session is null)
                return RedirectToAction("Index");
            return View(session);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(int id, UpdateSessionViewModel Update, CancellationToken ct)
        {
            if (!ModelState.IsValid)
                return View(Update);
            var result = await sessionServicess.UpdateSessionToAsync(id, Update, ct);
            if(!result)
            {
                ModelState.AddModelError(string.Empty, "Faild To Update Session");
                return View(Update);
            }
            TempData["SuccessMessage"] = "Session Update Successfully";
            return RedirectToAction("Index");
        }
        [HttpGet]
        public async Task<IActionResult> Delete(int id, CancellationToken ct)
        {
            var session = await sessionServicess.DetailsSession(id, ct);
            if(session is null)
            {
                TempData["ErrorMessage"] = "Session Not Found";
                return RedirectToAction("Index");   
            }
            return View(session);
        }
        [HttpPost]
        [ActionName("Delete")]
        public async Task<IActionResult>DeleteConfirmed(int id , CancellationToken ct)
        {
            var result = await sessionServicess.DeleteSessionAsync(id, ct);
            if(result)
            {
                TempData["SuccessMessage"] = "Session Delet Successfully";
                return RedirectToAction(nameof(Index));
            }
            TempData["ErrorMessage"] = "Cannot Delete Session With Active ";
            return RedirectToAction(nameof(Index));

        }

    }
}
