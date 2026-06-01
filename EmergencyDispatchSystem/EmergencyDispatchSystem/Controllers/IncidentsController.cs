using EmergencyDispatchSystem.Data;
using EmergencyDispatchSystem.Models;
using EmergencyDispatchSystem.Services;
using EmergencyDispatchSystem.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EmergencyDispatchSystem.Controllers;

[Authorize(Roles = "Admin,Manager,Dispatcher")]
public class IncidentsController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly IAiAnalysisService _aiAnalysisService;
    private readonly IDispatchRecommendationService _dispatchRecommendationService;
    private readonly IGeocodingService _geocodingService;

    public IncidentsController(
        ApplicationDbContext context,
        IAiAnalysisService aiAnalysisService,
        IDispatchRecommendationService dispatchRecommendationService,
        IGeocodingService geocodingService)
    {
        _context = context;
        _aiAnalysisService = aiAnalysisService;
        _dispatchRecommendationService = dispatchRecommendationService;
        _geocodingService = geocodingService;
    }

    [HttpGet]
    public async Task<IActionResult> Recommendation(int id)
    {
        var recommendation = await _dispatchRecommendationService.BuildRecommendationAsync(id);
        return View(recommendation);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateRecommendedAssignment(DispatchRecommendationViewModel model)
    {
        if (model.Incident == null && model.SelectedEmergencyUnitId == null)
        {
            TempData["Error"] = "Не передано дані для створення призначення.";
            return RedirectToAction(nameof(Index));
        }

        if (!model.SelectedEmergencyUnitId.HasValue ||
            !model.SelectedVehicleId.HasValue ||
            !model.SelectedCrewId.HasValue)
        {
            TempData["Error"] = "Оберіть підрозділ, машину та екіпаж.";
            return RedirectToAction(nameof(Recommendation), new { id = model.Incident?.Id });
        }

        var incidentId = model.Incident?.Id ?? 0;

        var result = await _dispatchRecommendationService.CreateAssignmentFromRecommendationAsync(
            incidentId,
            model.SelectedEmergencyUnitId.Value,
            model.SelectedVehicleId.Value,
            model.SelectedCrewId.Value,
            model.DispatcherComment);

        if (!result.Success)
        {
            TempData["Error"] = result.Error;
            return RedirectToAction(nameof(Recommendation), new { id = incidentId });
        }

        TempData["Success"] = "Призначення створено.";
        return RedirectToAction("Details", "DispatchAssignments", new { id = result.AssignmentId });
    }

    public async Task<IActionResult> Index(
        string? search,
        string? eventType,
        UrgencyLevel? urgencyLevel,
        IncidentStatus? status,
        IncidentSource? source,
        string sortBy = "created",
        string sortOrder = "desc",
        int page = 1)
    {
        const int pageSize = 10;

        var query = _context.Incidents
            .Include(x => x.DispatchAssignments)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            query = query.Where(x =>
                x.Transcript.Contains(search) ||
                (x.DetectedAddress != null && x.DetectedAddress.Contains(search)) ||
                x.EventType.Contains(search) ||
                x.EventTypeUk.Contains(search));
        }

        if (!string.IsNullOrWhiteSpace(eventType))
        {
            query = query.Where(x => x.EventType == eventType);
        }

        if (urgencyLevel.HasValue)
        {
            query = query.Where(x => x.UrgencyLevel == urgencyLevel.Value);
        }

        if (status.HasValue)
        {
            query = query.Where(x => x.Status == status.Value);
        }

        if (source.HasValue)
        {
            query = query.Where(x => x.Source == source.Value);
        }

        query = (sortBy, sortOrder) switch
        {
            ("event", "asc") => query.OrderBy(x => x.EventType),
            ("event", "desc") => query.OrderByDescending(x => x.EventType),
            ("urgency", "asc") => query.OrderBy(x => x.UrgencyLevel),
            ("urgency", "desc") => query.OrderByDescending(x => x.UrgencyLevel),
            ("confidence", "asc") => query.OrderBy(x => x.Confidence),
            ("confidence", "desc") => query.OrderByDescending(x => x.Confidence),
            ("status", "asc") => query.OrderBy(x => x.Status),
            ("status", "desc") => query.OrderByDescending(x => x.Status),
            ("created", "asc") => query.OrderBy(x => x.CreatedAt),
            _ => query.OrderByDescending(x => x.CreatedAt)
        };

        var totalItems = await query.CountAsync();

        var items = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        var model = new IncidentsIndexViewModel
        {
            Items = items,
            Search = search,
            EventType = eventType,
            UrgencyLevel = urgencyLevel,
            Status = status,
            Source = source,
            SortBy = sortBy,
            SortOrder = sortOrder,
            Page = page,
            PageSize = pageSize,
            TotalItems = totalItems
        };

        return View(model);
    }

    public async Task<IActionResult> Details(int id)
    {
        var incident = await _context.Incidents
            .Include(x => x.DispatchAssignments)
                .ThenInclude(x => x.EmergencyUnit)
            .Include(x => x.DispatchAssignments)
                .ThenInclude(x => x.Vehicle)
            .Include(x => x.DispatchAssignments)
                .ThenInclude(x => x.Crew)
            .FirstOrDefaultAsync(x => x.Id == id);

        if (incident == null)
        {
            return NotFound();
        }

        return View(incident);
    }

    [HttpGet]
    public IActionResult CreateText()
    {
        return View(new CreateTextIncidentViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateText(CreateTextIncidentViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var aiResult = await _aiAnalysisService.AnalyzeTextAsync(model.Text);

        if (aiResult.Result == null)
        {
            ModelState.AddModelError(string.Empty, aiResult.Error ?? "Не вдалося проаналізувати текст.");
            return View(model);
        }

        var incident = BuildIncidentFromAiResult(
            aiResult.Result,
            originalText: model.Text,
            source: IncidentSource.Text
        );

        await FillCoordinatesAsync(incident);

        _context.Incidents.Add(incident);
        await _context.SaveChangesAsync();

        return RedirectToAction(nameof(Details), new { id = incident.Id });
    }

    [HttpGet]
    public IActionResult CreateAudio()
    {
        return View(new CreateAudioIncidentViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateAudio(CreateAudioIncidentViewModel model)
    {
        if (!ModelState.IsValid || model.AudioFile == null)
        {
            return View(model);
        }

        var extension = Path.GetExtension(model.AudioFile.FileName).ToLowerInvariant();

        if (extension is not ".mp3" and not ".wav" and not ".m4a" and not ".ogg" and not ".webm")
        {
            ModelState.AddModelError(nameof(model.AudioFile), "Підтримуються тільки mp3, wav, m4a, ogg, webm.");
            return View(model);
        }

        var aiResult = await _aiAnalysisService.AnalyzeCallAsync(model.AudioFile);

        if (aiResult.Result == null)
        {
            ModelState.AddModelError(string.Empty, aiResult.Error ?? "Не вдалося проаналізувати аудіозвернення.");
            return View(model);
        }

        var incident = BuildIncidentFromAiResult(
            aiResult.Result,
            originalText: null,
            source: IncidentSource.Audio
        );

        await FillCoordinatesAsync(incident);

        _context.Incidents.Add(incident);
        await _context.SaveChangesAsync();

        return RedirectToAction(nameof(Details), new { id = incident.Id });
    }

    [Authorize(Roles = "Admin,Manager,Dispatcher")]
    public async Task<IActionResult> Edit(int id)
    {
        var incident = await _context.Incidents.FindAsync(id);

        if (incident == null)
        {
            return NotFound();
        }

        return View(incident);
    }

    [HttpPost]
    [Authorize(Roles = "Admin,Manager,Dispatcher")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Incident model)
    {
        if (id != model.Id)
        {
            return BadRequest();
        }

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var incident = await _context.Incidents.FindAsync(id);

        if (incident == null)
        {
            return NotFound();
        }

        incident.Transcript = model.Transcript;
        incident.EventType = model.EventType;
        incident.EventTypeUk = model.EventTypeUk;
        incident.UrgencyLevel = model.UrgencyLevel;
        incident.Confidence = model.Confidence;
        incident.DetectedAddress = model.DetectedAddress;
        incident.Latitude = model.Latitude;
        incident.Longitude = model.Longitude;
        incident.Status = model.Status;
        incident.Warning = model.Warning;

        if (!incident.Latitude.HasValue || !incident.Longitude.HasValue)
        {
            await FillCoordinatesAsync(incident);
        }

        await _context.SaveChangesAsync();

        return RedirectToAction(nameof(Details), new { id = incident.Id });
    }

    [Authorize(Roles = "Admin,Manager")]
    public async Task<IActionResult> Delete(int id)
    {
        var incident = await _context.Incidents
            .Include(x => x.DispatchAssignments)
            .FirstOrDefaultAsync(x => x.Id == id);

        if (incident == null)
        {
            return NotFound();
        }

        return View(incident);
    }

    [HttpPost, ActionName("Delete")]
    [Authorize(Roles = "Admin,Manager")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var incident = await _context.Incidents.FindAsync(id);

        if (incident == null)
        {
            return NotFound();
        }

        _context.Incidents.Remove(incident);
        await _context.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ChangeStatus(int id, IncidentStatus status)
    {
        var incident = await _context.Incidents.FindAsync(id);

        if (incident == null)
        {
            return NotFound();
        }

        incident.Status = status;
        await _context.SaveChangesAsync();

        return RedirectToAction(nameof(Details), new { id });
    }

    private async Task FillCoordinatesAsync(Incident incident)
    {
        if (string.IsNullOrWhiteSpace(incident.DetectedAddress))
        {
            return;
        }

        if (incident.Latitude.HasValue && incident.Longitude.HasValue)
        {
            return;
        }

        var settings = await _context.SystemSettings.FirstAsync();

        var result = await _geocodingService.GeocodeAsync(
            incident.DetectedAddress,
            settings.DefaultCity,
            settings.DefaultRegion,
            settings.DefaultCountry);

        if (result.Latitude.HasValue && result.Longitude.HasValue)
        {
            incident.Latitude = result.Latitude.Value;
            incident.Longitude = result.Longitude.Value;
            return;
        }

        if (!string.IsNullOrWhiteSpace(result.Error))
        {
            incident.Warning = string.IsNullOrWhiteSpace(incident.Warning)
                ? result.Error
                : $"{incident.Warning}; {result.Error}";
        }
    }

    private static Incident BuildIncidentFromAiResult(
        AiAnalysisResultDto result,
        string? originalText,
        IncidentSource source)
    {
        return new Incident
        {
            OriginalText = originalText,
            Transcript = result.Transcript,
            EventType = result.Event_Type,
            EventTypeUk = result.Event_Type_Uk,
            UrgencyLevel = ParseUrgency(result.Urgency_Level),
            Confidence = result.Confidence,
            DetectedAddress = result.Detected_Address,
            Source = source,
            Status = IncidentStatus.New,
            Warning = result.Warning,
            CreatedAt = DateTime.UtcNow
        };
    }

    private static UrgencyLevel ParseUrgency(string value)
    {
        if (Enum.TryParse<UrgencyLevel>(value, ignoreCase: true, out var parsed))
        {
            return parsed;
        }

        return UrgencyLevel.LOW;
    }
}