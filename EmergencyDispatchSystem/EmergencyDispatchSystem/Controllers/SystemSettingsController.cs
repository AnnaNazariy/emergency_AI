using EmergencyDispatchSystem.Data;
using EmergencyDispatchSystem.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EmergencyDispatchSystem.Controllers;

[Authorize(Roles = "Admin,Manager")]
public class SystemSettingsController : Controller
{
    private readonly ApplicationDbContext _context;

    public SystemSettingsController(ApplicationDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var settings = await _context.SystemSettings.FirstAsync();

        var model = new SystemSettingsViewModel
        {
            Id = settings.Id,
            AiServiceBaseUrl = settings.AiServiceBaseUrl,
            MaxSearchDistanceKm = settings.MaxSearchDistanceKm,
            MinAiConfidence = settings.MinAiConfidence,
            AutoRecommendUnit = settings.AutoRecommendUnit,
            AutoRecommendVehicle = settings.AutoRecommendVehicle,
            DefaultCity = settings.DefaultCity,
            DefaultRegion = settings.DefaultRegion,
            DefaultCountry = settings.DefaultCountry
        };

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Index(SystemSettingsViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var settings = await _context.SystemSettings.FirstOrDefaultAsync(x => x.Id == model.Id);

        if (settings == null)
        {
            return NotFound();
        }

        settings.AiServiceBaseUrl = model.AiServiceBaseUrl.Trim();
        settings.MaxSearchDistanceKm = model.MaxSearchDistanceKm;
        settings.MinAiConfidence = model.MinAiConfidence;
        settings.AutoRecommendUnit = model.AutoRecommendUnit;
        settings.AutoRecommendVehicle = model.AutoRecommendVehicle;
        settings.DefaultCity = model.DefaultCity.Trim();
        settings.DefaultRegion = model.DefaultRegion.Trim();
        settings.DefaultCountry = model.DefaultCountry.Trim();
        settings.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        TempData["Success"] = "Налаштування системи збережено.";
        return RedirectToAction(nameof(Index));
    }
}