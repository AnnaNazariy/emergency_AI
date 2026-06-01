using EmergencyDispatchSystem.Data;
using EmergencyDispatchSystem.Models;
using EmergencyDispatchSystem.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EmergencyDispatchSystem.Controllers;

[Authorize(Roles = "Admin,Manager,Dispatcher")]
public class DispatchAssignmentsController : Controller
{
    private readonly ApplicationDbContext _context;

    public DispatchAssignmentsController(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index(
        string? search,
        AssignmentStatus? status,
        string sortBy = "created",
        string sortOrder = "desc",
        int page = 1)
    {
        const int pageSize = 10;

        var query = _context.DispatchAssignments
            .Include(x => x.Incident)
            .Include(x => x.EmergencyUnit)
            .Include(x => x.Vehicle)
            .Include(x => x.Crew)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            query = query.Where(x =>
                x.Incident!.Transcript.Contains(search) ||
                x.Incident.EventTypeUk.Contains(search) ||
                x.EmergencyUnit!.Name.Contains(search) ||
                x.Vehicle!.Name.Contains(search) ||
                x.Crew!.Name.Contains(search));
        }

        if (status.HasValue)
        {
            query = query.Where(x => x.Status == status.Value);
        }

        query = (sortBy, sortOrder) switch
        {
            ("status", "asc") => query.OrderBy(x => x.Status),
            ("status", "desc") => query.OrderByDescending(x => x.Status),

            ("distance", "asc") => query.OrderBy(x => x.DistanceKm),
            ("distance", "desc") => query.OrderByDescending(x => x.DistanceKm),

            ("incident", "asc") => query.OrderBy(x => x.Incident!.EventTypeUk),
            ("incident", "desc") => query.OrderByDescending(x => x.Incident!.EventTypeUk),

            ("created", "asc") => query.OrderBy(x => x.CreatedAt),

            _ => query.OrderByDescending(x => x.CreatedAt)
        };

        var totalItems = await query.CountAsync();

        var items = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        var model = new DispatchAssignmentsIndexViewModel
        {
            Items = items,
            Search = search,
            Status = status,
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
        var assignment = await _context.DispatchAssignments
            .Include(x => x.Incident)
            .Include(x => x.EmergencyUnit)
            .Include(x => x.Vehicle)
            .Include(x => x.Crew)
                .ThenInclude(x => x!.CrewMembers)
            .FirstOrDefaultAsync(x => x.Id == id);

        if (assignment == null)
        {
            return NotFound();
        }

        return View(assignment);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Confirm(int id)
    {
        var assignment = await LoadAssignmentAsync(id);

        if (assignment == null)
        {
            return NotFound();
        }

        assignment.Status = AssignmentStatus.Confirmed;
        assignment.ConfirmedAt = DateTime.UtcNow;

        if (assignment.Incident != null)
        {
            assignment.Incident.Status = IncidentStatus.Assigned;
        }

        if (assignment.Vehicle != null)
        {
            assignment.Vehicle.Status = VehicleStatus.Busy;
        }

        if (assignment.Crew != null)
        {
            assignment.Crew.Status = CrewStatus.Busy;
        }

        await _context.SaveChangesAsync();

        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Send(int id)
    {
        var assignment = await LoadAssignmentAsync(id);

        if (assignment == null)
        {
            return NotFound();
        }

        assignment.Status = AssignmentStatus.Sent;

        if (assignment.Incident != null)
        {
            assignment.Incident.Status = IncidentStatus.Assigned;
        }

        if (assignment.Vehicle != null)
        {
            assignment.Vehicle.Status = VehicleStatus.Busy;
        }

        if (assignment.Crew != null)
        {
            assignment.Crew.Status = CrewStatus.Busy;
        }

        await _context.SaveChangesAsync();

        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> MarkAccepted(int id)
    {
        return await ChangeStatusAsync(id, AssignmentStatus.Accepted, IncidentStatus.InProgress, false);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> MarkArrived(int id)
    {
        return await ChangeStatusAsync(id, AssignmentStatus.Arrived, IncidentStatus.InProgress, false);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Complete(int id)
    {
        return await ChangeStatusAsync(id, AssignmentStatus.Completed, IncidentStatus.Completed, true);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Cancel(int id)
    {
        return await ChangeStatusAsync(id, AssignmentStatus.Cancelled, IncidentStatus.Cancelled, true);
    }

    [Authorize(Roles = "Admin,Manager")]
    public async Task<IActionResult> Delete(int id)
    {
        var assignment = await _context.DispatchAssignments
            .Include(x => x.Incident)
            .Include(x => x.EmergencyUnit)
            .Include(x => x.Vehicle)
            .Include(x => x.Crew)
            .FirstOrDefaultAsync(x => x.Id == id);

        if (assignment == null)
        {
            return NotFound();
        }

        return View(assignment);
    }

    [HttpPost, ActionName("Delete")]
    [Authorize(Roles = "Admin,Manager")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var assignment = await _context.DispatchAssignments.FindAsync(id);

        if (assignment == null)
        {
            return NotFound();
        }

        _context.DispatchAssignments.Remove(assignment);
        await _context.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }

    private async Task<DispatchAssignment?> LoadAssignmentAsync(int id)
    {
        return await _context.DispatchAssignments
            .Include(x => x.Incident)
            .Include(x => x.Vehicle)
            .Include(x => x.Crew)
            .FirstOrDefaultAsync(x => x.Id == id);
    }
    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var assignment = await _context.DispatchAssignments
            .Include(x => x.Incident)
            .FirstOrDefaultAsync(x => x.Id == id);

        if (assignment == null)
        {
            return NotFound();
        }

        if (assignment.Status != AssignmentStatus.Recommended)
        {
            TempData["Error"] = "Редагувати можна тільки рекомендоване призначення до підтвердження.";
            return RedirectToAction(nameof(Details), new { id });
        }

        var model = new DispatchAssignmentEditViewModel
        {
            Id = assignment.Id,
            IncidentId = assignment.IncidentId,
            IncidentTitle = assignment.Incident?.EventTypeUk ?? $"Звернення #{assignment.IncidentId}",
            EmergencyUnitId = assignment.EmergencyUnitId ?? 0,
            VehicleId = assignment.VehicleId ?? 0,
            CrewId = assignment.CrewId ?? 0,
            DispatcherComment = assignment.DispatcherComment,
            EmergencyUnits = await BuildEmergencyUnitItemsAsync(),
            Vehicles = await BuildVehicleItemsAsync(),
            Crews = await BuildCrewItemsAsync()
        };

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(DispatchAssignmentEditViewModel model)
    {
        if (!ModelState.IsValid)
        {
            model.EmergencyUnits = await BuildEmergencyUnitItemsAsync();
            model.Vehicles = await BuildVehicleItemsAsync();
            model.Crews = await BuildCrewItemsAsync();
            return View(model);
        }

        var assignment = await _context.DispatchAssignments
            .Include(x => x.Incident)
            .FirstOrDefaultAsync(x => x.Id == model.Id);

        if (assignment == null)
        {
            return NotFound();
        }

        if (assignment.Status != AssignmentStatus.Recommended)
        {
            TempData["Error"] = "Редагувати можна тільки рекомендоване призначення до підтвердження.";
            return RedirectToAction(nameof(Details), new { id = assignment.Id });
        }

        var unit = await _context.EmergencyUnits
            .FirstOrDefaultAsync(x => x.Id == model.EmergencyUnitId && x.IsActive);

        var vehicle = await _context.Vehicles
            .FirstOrDefaultAsync(x => x.Id == model.VehicleId && x.Status == VehicleStatus.Available);

        var crew = await _context.Crews
            .Include(x => x.CrewMembers)
            .FirstOrDefaultAsync(x =>
                x.Id == model.CrewId &&
                x.Status == CrewStatus.Available &&
                x.CrewMembers.Any(m => m.IsActive));

        if (unit == null || vehicle == null || crew == null)
        {
            ModelState.AddModelError(string.Empty, "Оберіть активний підрозділ, доступну машину та доступний екіпаж.");

            model.EmergencyUnits = await BuildEmergencyUnitItemsAsync();
            model.Vehicles = await BuildVehicleItemsAsync();
            model.Crews = await BuildCrewItemsAsync();

            return View(model);
        }

        assignment.EmergencyUnitId = unit.Id;
        assignment.VehicleId = vehicle.Id;
        assignment.CrewId = crew.Id;
        assignment.DispatcherComment = model.DispatcherComment;

        if (assignment.Incident?.Latitude != null && assignment.Incident.Longitude != null)
        {
            assignment.DistanceKm = EmergencyDispatchSystem.Helpers.GeoHelper.CalculateDistanceKm(
                assignment.Incident.Latitude.Value,
                assignment.Incident.Longitude.Value,
                unit.Latitude,
                unit.Longitude);
        }

        await _context.SaveChangesAsync();

        return RedirectToAction(nameof(Details), new { id = assignment.Id });
    }
    private async Task<IActionResult> ChangeStatusAsync(
        int id,
        AssignmentStatus assignmentStatus,
        IncidentStatus incidentStatus,
        bool releaseResources)
    {
        var assignment = await LoadAssignmentAsync(id);

        if (assignment == null)
        {
            return NotFound();
        }

        if (assignment.Status == AssignmentStatus.Completed ||
            assignment.Status == AssignmentStatus.Cancelled)
        {
            return RedirectToAction(nameof(Details), new { id });
        }

        assignment.Status = assignmentStatus;

        if (assignmentStatus == AssignmentStatus.Accepted && assignment.ConfirmedAt == null)
        {
            assignment.ConfirmedAt = DateTime.UtcNow;
        }

        if (assignmentStatus == AssignmentStatus.Completed ||
            assignmentStatus == AssignmentStatus.Cancelled)
        {
            assignment.CompletedAt = DateTime.UtcNow;
        }

        if (assignment.Incident != null)
        {
            assignment.Incident.Status = incidentStatus;
        }

        if (assignment.Vehicle != null)
        {
            assignment.Vehicle.Status = releaseResources
                ? VehicleStatus.Available
                : VehicleStatus.Busy;
        }

        if (assignment.Crew != null)
        {
            assignment.Crew.Status = releaseResources
                ? CrewStatus.Available
                : CrewStatus.Busy;
        }

        await _context.SaveChangesAsync();

        return RedirectToAction(nameof(Details), new { id });
    }


    private async Task<List<Microsoft.AspNetCore.Mvc.Rendering.SelectListItem>> BuildEmergencyUnitItemsAsync()
    {
        return await _context.EmergencyUnits
            .Where(x => x.IsActive)
            .OrderBy(x => x.Name)
            .Select(x => new Microsoft.AspNetCore.Mvc.Rendering.SelectListItem
            {
                Value = x.Id.ToString(),
                Text = x.Name + " / " + x.UnitType
            })
            .ToListAsync();
    }

    private async Task<List<Microsoft.AspNetCore.Mvc.Rendering.SelectListItem>> BuildVehicleItemsAsync()
    {
        return await _context.Vehicles
            .Include(x => x.EmergencyUnit)
            .Where(x => x.Status == VehicleStatus.Available)
            .OrderBy(x => x.Name)
            .Select(x => new Microsoft.AspNetCore.Mvc.Rendering.SelectListItem
            {
                Value = x.Id.ToString(),
                Text = x.Name + " / " + x.PlateNumber + " / " + x.EmergencyUnit!.Name
            })
            .ToListAsync();
    }

    private async Task<List<Microsoft.AspNetCore.Mvc.Rendering.SelectListItem>> BuildCrewItemsAsync()
    {
        return await _context.Crews
            .Include(x => x.EmergencyUnit)
            .Include(x => x.CrewMembers)
            .Where(x => x.Status == CrewStatus.Available && x.CrewMembers.Any(m => m.IsActive))
            .OrderBy(x => x.Name)
            .Select(x => new Microsoft.AspNetCore.Mvc.Rendering.SelectListItem
            {
                Value = x.Id.ToString(),
                Text = x.Name + " / " + x.EmergencyUnit!.Name
            })
            .ToListAsync();
    }


}