using EmergencyDispatchSystem.Data;
using EmergencyDispatchSystem.Models;
using EmergencyDispatchSystem.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EmergencyDispatchSystem.Controllers;

[Authorize(Roles = "Admin,Manager,Dispatcher")]
public class DispatcherPanelController : Controller
{
    private readonly ApplicationDbContext _context;

    public DispatcherPanelController(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var model = new DispatcherPanelViewModel
        {
            TotalNewIncidents = await _context.Incidents.CountAsync(x => x.Status == IncidentStatus.New),

            TotalCriticalIncidents = await _context.Incidents.CountAsync(x =>
                x.Status != IncidentStatus.Completed &&
                x.Status != IncidentStatus.Cancelled &&
                x.UrgencyLevel == UrgencyLevel.CRITICAL),

            TotalActiveAssignments = await _context.DispatchAssignments.CountAsync(x =>
                x.Status != AssignmentStatus.Completed &&
                x.Status != AssignmentStatus.Cancelled),

            TotalAvailableVehicles = await _context.Vehicles.CountAsync(x =>
                x.Status == VehicleStatus.Available),

            NewIncidents = await _context.Incidents
                .Where(x => x.Status == IncidentStatus.New)
                .OrderByDescending(x => x.CreatedAt)
                .Take(8)
                .ToListAsync(),

            CriticalIncidents = await _context.Incidents
                .Where(x =>
                    x.Status != IncidentStatus.Completed &&
                    x.Status != IncidentStatus.Cancelled &&
                    x.UrgencyLevel == UrgencyLevel.CRITICAL)
                .OrderByDescending(x => x.CreatedAt)
                .Take(8)
                .ToListAsync(),

            ActiveAssignments = await _context.DispatchAssignments
                .Include(x => x.Incident)
                .Include(x => x.Vehicle)
                .Include(x => x.Crew)
                .Include(x => x.EmergencyUnit)
                .Where(x =>
                    x.Status != AssignmentStatus.Completed &&
                    x.Status != AssignmentStatus.Cancelled)
                .OrderByDescending(x => x.CreatedAt)
                .Take(8)
                .ToListAsync(),

            AvailableVehicles = await _context.Vehicles
                .Include(x => x.EmergencyUnit)
                .Where(x => x.Status == VehicleStatus.Available)
                .OrderByDescending(x => x.LastTelemetryAt)
                .Take(8)
                .ToListAsync(),

            BusyVehicles = await _context.Vehicles
                .Include(x => x.EmergencyUnit)
                .Where(x => x.Status == VehicleStatus.Busy)
                .OrderByDescending(x => x.LastTelemetryAt)
                .Take(8)
                .ToListAsync()
        };

        return View(model);
    }
}