using EmergencyDispatchSystem.Data;
using EmergencyDispatchSystem.Helpers;
using EmergencyDispatchSystem.Models;
using EmergencyDispatchSystem.ViewModels;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace EmergencyDispatchSystem.Services;

public class DispatchRecommendationService : IDispatchRecommendationService
{
    private readonly ApplicationDbContext _context;

    public DispatchRecommendationService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<DispatchRecommendationViewModel> BuildRecommendationAsync(int incidentId)
    {
        var incident = await _context.Incidents
            .FirstOrDefaultAsync(x => x.Id == incidentId);

        if (incident == null)
        {
            return Fail("Звернення не знайдено.");
        }

        if (!incident.Latitude.HasValue || !incident.Longitude.HasValue)
        {
            return new DispatchRecommendationViewModel
            {
                Success = false,
                Message = "Для автоматичної рекомендації потрібно вказати координати звернення.",
                Incident = incident
            };
        }

        var settings = await _context.SystemSettings.FirstAsync();

        var rule = await _context.ResponseRules
            .Where(x =>
                x.IsActive &&
                x.EventType == incident.EventType &&
                x.UrgencyLevel == incident.UrgencyLevel)
            .OrderBy(x => x.Priority)
            .FirstOrDefaultAsync();

        if (rule == null)
        {
            return new DispatchRecommendationViewModel
            {
                Success = false,
                Message = "Не знайдено активне правило реагування для цього типу події та рівня терміновості.",
                Incident = incident
            };
        }

        var allUnits = await _context.EmergencyUnits
            .Where(x => x.IsActive && x.UnitType == rule.RequiredUnitType)
            .OrderBy(x => x.Name)
            .ToListAsync();

        var allVehicles = await _context.Vehicles
            .Where(x => x.VehicleType == rule.RequiredUnitType && x.Status == VehicleStatus.Available)
            .Include(x => x.EmergencyUnit)
            .OrderBy(x => x.Name)
            .ToListAsync();

        var allCrews = await _context.Crews
            .Where(x => x.Status == CrewStatus.Available)
            .Include(x => x.EmergencyUnit)
            .Include(x => x.CrewMembers)
            .OrderBy(x => x.Name)
            .ToListAsync();

        var unitCandidates = allUnits
            .Select(unit => new
            {
                Unit = unit,
                DistanceKm = GeoHelper.CalculateDistanceKm(
                    incident.Latitude.Value,
                    incident.Longitude.Value,
                    unit.Latitude,
                    unit.Longitude)
            })
            .Where(x => x.DistanceKm <= settings.MaxSearchDistanceKm)
            .OrderBy(x => x.DistanceKm)
            .ToList();

        foreach (var candidate in unitCandidates)
        {
            var vehicle = allVehicles
                .FirstOrDefault(x => x.EmergencyUnitId == candidate.Unit.Id);

            var crew = allCrews
                .FirstOrDefault(x =>
                    x.EmergencyUnitId == candidate.Unit.Id &&
                    x.CrewMembers.Any(m => m.IsActive));

            if (vehicle != null && crew != null)
            {
                return new DispatchRecommendationViewModel
                {
                    Success = true,
                    Message = "Рекомендацію сформовано. За потреби диспетчер може змінити підрозділ, машину або екіпаж.",
                    Incident = incident,
                    ResponseRule = rule,
                    EmergencyUnit = candidate.Unit,
                    Vehicle = vehicle,
                    Crew = crew,
                    DistanceKm = candidate.DistanceKm,
                    SelectedEmergencyUnitId = candidate.Unit.Id,
                    SelectedVehicleId = vehicle.Id,
                    SelectedCrewId = crew.Id,
                    EmergencyUnits = BuildUnitItems(allUnits),
                    Vehicles = BuildVehicleItems(allVehicles),
                    Crews = BuildCrewItems(allCrews)
                };
            }
        }

        return new DispatchRecommendationViewModel
        {
            Success = false,
            Message = "Автоматично підібрати повний комплект ресурсів не вдалося, але диспетчер може обрати доступні ресурси вручну.",
            Incident = incident,
            ResponseRule = rule,
            EmergencyUnits = BuildUnitItems(allUnits),
            Vehicles = BuildVehicleItems(allVehicles),
            Crews = BuildCrewItems(allCrews)
        };
    }

    public async Task<(bool Success, string? Error, int? AssignmentId)> CreateAssignmentFromRecommendationAsync(
        int incidentId,
        int emergencyUnitId,
        int vehicleId,
        int crewId,
        string? dispatcherComment)
    {
        var incident = await _context.Incidents
            .FirstOrDefaultAsync(x => x.Id == incidentId);

        if (incident == null)
        {
            return (false, "Звернення не знайдено.", null);
        }

        var unit = await _context.EmergencyUnits
            .FirstOrDefaultAsync(x => x.Id == emergencyUnitId && x.IsActive);

        if (unit == null)
        {
            return (false, "Підрозділ не знайдено або він неактивний.", null);
        }

        var vehicle = await _context.Vehicles
            .FirstOrDefaultAsync(x => x.Id == vehicleId && x.Status == VehicleStatus.Available);

        if (vehicle == null)
        {
            return (false, "Машину не знайдено або вона недоступна.", null);
        }

        var crew = await _context.Crews
            .Include(x => x.CrewMembers)
            .FirstOrDefaultAsync(x =>
                x.Id == crewId &&
                x.Status == CrewStatus.Available &&
                x.CrewMembers.Any(m => m.IsActive));

        if (crew == null)
        {
            return (false, "Екіпаж не знайдено або він недоступний.", null);
        }

        double? distanceKm = null;

        if (incident.Latitude.HasValue && incident.Longitude.HasValue)
        {
            distanceKm = GeoHelper.CalculateDistanceKm(
                incident.Latitude.Value,
                incident.Longitude.Value,
                unit.Latitude,
                unit.Longitude);
        }

        var assignment = new DispatchAssignment
        {
            IncidentId = incident.Id,
            EmergencyUnitId = unit.Id,
            VehicleId = vehicle.Id,
            CrewId = crew.Id,
            DistanceKm = distanceKm,
            DispatcherComment = dispatcherComment,
            Status = AssignmentStatus.Recommended,
            CreatedAt = DateTime.UtcNow
        };

        _context.DispatchAssignments.Add(assignment);

        incident.Status = IncidentStatus.Assigned;

        await _context.SaveChangesAsync();

        return (true, null, assignment.Id);
    }

    private static List<SelectListItem> BuildUnitItems(List<EmergencyUnit> units)
    {
        return units
            .Select(x => new SelectListItem
            {
                Value = x.Id.ToString(),
                Text = $"{x.Name} ({x.UnitType})"
            })
            .ToList();
    }

    private static List<SelectListItem> BuildVehicleItems(List<Vehicle> vehicles)
    {
        return vehicles
            .Select(x => new SelectListItem
            {
                Value = x.Id.ToString(),
                Text = $"{x.Name} / {x.PlateNumber} / {x.EmergencyUnit?.Name}"
            })
            .ToList();
    }

    private static List<SelectListItem> BuildCrewItems(List<Crew> crews)
    {
        return crews
            .Select(x => new SelectListItem
            {
                Value = x.Id.ToString(),
                Text = $"{x.Name} / {x.EmergencyUnit?.Name}"
            })
            .ToList();
    }

    private static DispatchRecommendationViewModel Fail(string message)
    {
        return new DispatchRecommendationViewModel
        {
            Success = false,
            Message = message
        };
    }
}