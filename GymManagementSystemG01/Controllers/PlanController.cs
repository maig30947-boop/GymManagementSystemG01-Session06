using GymManagementSystemG01.Services.Interfaces;
using GymManagementSystemG01.ViewModels.Plans;
using Microsoft.AspNetCore.Mvc;

namespace GymManagementSystemG01.Controllers
{
    public class PlanController : Controller
    {
        private readonly IPlanService _planService;

        public PlanController(IPlanService planService)
        {
            _planService = planService;
        }

        public async Task<IActionResult> Index(CancellationToken ct)
        {
            var planViewModels = await _planService.GetAllPlansAsync(ct);
            return View(planViewModels);
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id, CancellationToken ct)
        {
            var plan = await _planService.GetPlanViewModelAsync(id, ct);

            if (plan is null)
            {
                TempData["ErrorMessage"] = "Plan Can't be Editable";
                return RedirectToAction(nameof(Index));
            }

            return View(plan);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, UpdatePlanViewModel UpdatedPlan, CancellationToken ct)
        {
            if (!ModelState.IsValid) return View(UpdatedPlan);

            var result = await _planService.UpdatePlanAsync(id, UpdatedPlan, ct);

            if (!result)
            {
                TempData["ErrorMessage"] = "Can not Update Plan, System issue";
                return RedirectToAction(nameof(Index));
            }

            TempData["SuccessMessage"] = "Plan Updated Successfully!";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleStatus(int id, CancellationToken ct)
        {
            var result = await _planService.ToggleActivationAsync(id, ct);

            if (result)
                TempData["SuccessMessage"] = "Plan Status Changed";
            else
                TempData["ErrorMessage"] = "Failed to Change Plan Status";

            return RedirectToAction(nameof(Index));
        }
    }
}