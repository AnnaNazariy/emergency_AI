using EmergencyDispatchSystem.Services;
using EmergencyDispatchSystem.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EmergencyDispatchSystem.Controllers;

[Authorize(Roles = "Admin,Manager")]
public class AiTrainingController : Controller
{
    private readonly IAiTrainingService _aiTrainingService;
    private readonly IAiEvaluationService _aiEvaluationService;

    public AiTrainingController(
        IAiTrainingService aiTrainingService,
        IAiEvaluationService aiEvaluationService)
    {
        _aiTrainingService = aiTrainingService;
        _aiEvaluationService = aiEvaluationService;
    }

    public async Task<IActionResult> Index()
    {
        ViewBag.SamplesInfo = (await _aiTrainingService.GetSamplesInfoAsync()).Result;
        ViewBag.TrainingStatus = (await _aiTrainingService.GetTrainingStatusAsync()).Result;
        ViewBag.Classes = (await _aiEvaluationService.GetClassesAsync()).Result;

        return View(new AiTrainingSampleRequestViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AddSample(AiTrainingSampleRequestViewModel model)
    {
        if (!ModelState.IsValid)
        {
            TempData["Error"] = "Заповніть усі поля прикладу.";
            return RedirectToAction(nameof(Index));
        }

        var result = await _aiTrainingService.AddTrainingSampleAsync(model);

        if (!result.Success)
        {
            TempData["Error"] = result.Error ?? "Не вдалося додати навчальний приклад.";
            return RedirectToAction(nameof(Index));
        }

        TempData["Success"] = "Навчальний приклад додано.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> StartTraining()
    {
        var result = await _aiTrainingService.StartTrainingAsync();

        if (!result.Success)
        {
            TempData["Error"] = result.Error ?? "Не вдалося запустити донавчання.";
            return RedirectToAction(nameof(Index));
        }

        TempData["Success"] = "Донавчання запущено.";
        return RedirectToAction(nameof(Index));
    }
}