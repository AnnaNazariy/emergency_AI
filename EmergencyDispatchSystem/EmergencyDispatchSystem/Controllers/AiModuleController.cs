using EmergencyDispatchSystem.Services;
using EmergencyDispatchSystem.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EmergencyDispatchSystem.Controllers;

[Authorize(Roles = "Admin,Manager")]
public class AiModuleController : Controller
{
    private readonly IAiSettingsService _aiSettingsService;

    public AiModuleController(IAiSettingsService aiSettingsService)
    {
        _aiSettingsService = aiSettingsService;
    }

    public async Task<IActionResult> Index()
    {
        ViewBag.Health = await _aiSettingsService.CheckHealthAsync();

        var settings = await _aiSettingsService.GetSettingsAsync();

        if (settings == null)
        {
            settings = new AiSettingsViewModel();
            ViewBag.AiSettingsError = "Не вдалося отримати налаштування Python AI-сервісу.";
        }

        return View(settings);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Index(AiSettingsViewModel model)
    {
        if (!ModelState.IsValid)
        {
            ViewBag.Health = await _aiSettingsService.CheckHealthAsync();
            return View(model);
        }

        var result = await _aiSettingsService.UpdateSettingsAsync(model);

        if (!result.Success)
        {
            ModelState.AddModelError(string.Empty, result.Error ?? "Не вдалося оновити налаштування AI-модуля.");
            ViewBag.Health = await _aiSettingsService.CheckHealthAsync();
            return View(model);
        }

        TempData["Success"] = "Налаштування Python AI-модуля оновлено.";
        return RedirectToAction(nameof(Index));
    }
}