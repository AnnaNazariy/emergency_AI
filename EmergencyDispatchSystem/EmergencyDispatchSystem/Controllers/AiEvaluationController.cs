using EmergencyDispatchSystem.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EmergencyDispatchSystem.Controllers;

[Authorize(Roles = "Admin,Manager")]
public class AiEvaluationController : Controller
{
    private readonly IAiEvaluationService _aiEvaluationService;

    public AiEvaluationController(IAiEvaluationService aiEvaluationService)
    {
        _aiEvaluationService = aiEvaluationService;
    }

    public IActionResult Index()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> EvaluateZeroShot()
    {
        var result = await _aiEvaluationService.EvaluateZeroShotAsync();

        if (result.Result == null)
        {
            TempData["Error"] = result.Error ?? "Не вдалося виконати оцінювання zero-shot моделі.";
            return RedirectToAction(nameof(Index));
        }

        return View("Result", result.Result);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> EvaluateTrained()
    {
        var result = await _aiEvaluationService.EvaluateTrainedAsync();

        if (result.Result == null)
        {
            TempData["Error"] = result.Error ?? "Не вдалося виконати оцінювання навченої моделі.";
            return RedirectToAction(nameof(Index));
        }

        return View("Result", result.Result);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> EvaluateAll()
    {
        var result = await _aiEvaluationService.EvaluateAllAsync();

        if (result.Result == null)
        {
            TempData["Error"] = result.Error ?? "Не вдалося виконати порівняння моделей.";
            return RedirectToAction(nameof(Index));
        }

        return View("Compare", result.Result);
    }
}