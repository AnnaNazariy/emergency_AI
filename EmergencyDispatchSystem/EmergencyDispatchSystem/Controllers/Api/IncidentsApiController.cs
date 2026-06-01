using EmergencyDispatchSystem.Data;
using EmergencyDispatchSystem.Models;
using EmergencyDispatchSystem.Services;
using EmergencyDispatchSystem.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EmergencyDispatchSystem.Controllers.Api;

[ApiController]
[Route("api/incidents")]
public class IncidentsApiController : ControllerBase
{
    private readonly ApplicationDbContext _context;
    private readonly IAiAnalysisService _aiAnalysisService;
    private readonly IGeocodingService _geocodingService;

    public IncidentsApiController(
        ApplicationDbContext context,
        IAiAnalysisService aiAnalysisService,
        IGeocodingService geocodingService)
    {
        _context = context;
        _aiAnalysisService = aiAnalysisService;
        _geocodingService = geocodingService;
    }

    [HttpPost("text")]
    public async Task<IActionResult> CreateFromText(ApiTextIncidentRequest request)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        var aiResult = await _aiAnalysisService.AnalyzeTextAsync(request.Text);

        if (aiResult.Result == null)
        {
            return BadRequest(new
            {
                message = "Не вдалося проаналізувати текстове звернення.",
                error = aiResult.Error
            });
        }

        var incident = BuildIncidentFromAiResult(
            aiResult.Result,
            originalText: request.Text,
            source: IncidentSource.Api
        );

        await FillCoordinatesAsync(incident);

        _context.Incidents.Add(incident);
        await _context.SaveChangesAsync();

        return Ok(BuildResponse(incident));
    }

    [HttpPost("audio")]
    public async Task<IActionResult> CreateFromAudio(IFormFile file)
    {
        if (file == null || file.Length == 0)
        {
            return BadRequest(new
            {
                message = "Аудіофайл не передано."
            });
        }

        var extension = Path.GetExtension(file.FileName).ToLowerInvariant();

        if (extension is not ".mp3" and not ".wav" and not ".m4a" and not ".ogg" and not ".webm")
        {
            return BadRequest(new
            {
                message = "Підтримуються тільки mp3, wav, m4a, ogg, webm."
            });
        }

        var aiResult = await _aiAnalysisService.AnalyzeCallAsync(file);

        if (aiResult.Result == null)
        {
            return BadRequest(new
            {
                message = "Не вдалося проаналізувати аудіозвернення.",
                error = aiResult.Error
            });
        }

        var incident = BuildIncidentFromAiResult(
            aiResult.Result,
            originalText: null,
            source: IncidentSource.Api
        );

        await FillCoordinatesAsync(incident);

        _context.Incidents.Add(incident);
        await _context.SaveChangesAsync();

        return Ok(BuildResponse(incident));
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

    private static ApiIncidentResponse BuildResponse(Incident incident)
    {
        return new ApiIncidentResponse
        {
            IncidentId = incident.Id,
            Transcript = incident.Transcript,
            EventType = incident.EventType,
            EventTypeUk = incident.EventTypeUk,
            UrgencyLevel = incident.UrgencyLevel.ToString(),
            Confidence = incident.Confidence,
            DetectedAddress = incident.DetectedAddress,
            Warning = incident.Warning,
            Status = incident.Status.ToString(),
            Source = incident.Source.ToString(),
            CreatedAt = incident.CreatedAt
        };
    }
}