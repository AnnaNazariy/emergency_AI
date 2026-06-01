using EmergencyDispatchSystem.Data;
using EmergencyDispatchSystem.Models;
using EmergencyDispatchSystem.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace EmergencyDispatchSystem.Controllers;

[Authorize(Roles = "Admin,Manager,Dispatcher")]
public class VehiclesController : Controller
{
    private readonly ApplicationDbContext _context;

    public VehiclesController(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index(
        string? search,
        UnitType? vehicleType,
        VehicleStatus? status,
        int? emergencyUnitId,
        string sortBy = "name",
        string sortOrder = "asc",
        int page = 1)
    {
        const int pageSize = 10;

        var query = _context.Vehicles
            .Include(x => x.EmergencyUnit)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            query = query.Where(x =>
                x.Name.Contains(search) ||
                x.PlateNumber.Contains(search));
        }

        if (vehicleType.HasValue)
        {
            query = query.Where(x => x.VehicleType == vehicleType.Value);
        }

        if (status.HasValue)
        {
            query = query.Where(x => x.Status == status.Value);
        }

        if (emergencyUnitId.HasValue)
        {
            query = query.Where(x => x.EmergencyUnitId == emergencyUnitId.Value);
        }

        query = (sortBy, sortOrder) switch
        {
            ("plate", "asc") => query.OrderBy(x => x.PlateNumber),
            ("plate", "desc") => query.OrderByDescending(x => x.PlateNumber),

            ("type", "asc") => query.OrderBy(x => x.VehicleType),
            ("type", "desc") => query.OrderByDescending(x => x.VehicleType),

            ("status", "asc") => query.OrderBy(x => x.Status),
            ("status", "desc") => query.OrderByDescending(x => x.Status),

            ("unit", "asc") => query.OrderBy(x => x.EmergencyUnit!.Name),
            ("unit", "desc") => query.OrderByDescending(x => x.EmergencyUnit!.Name),

            ("name", "desc") => query.OrderByDescending(x => x.Name),

            _ => query.OrderBy(x => x.Name)
        };

        var totalItems = await query.CountAsync();

        var items = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        var model = new VehiclesIndexViewModel
        {
            Items = items,
            Search = search,
            VehicleType = vehicleType,
            Status = status,
            EmergencyUnitId = emergencyUnitId,
            Units = await _context.EmergencyUnits.OrderBy(x => x.Name).ToListAsync(),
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
        var vehicle = await _context.Vehicles
            .Include(x => x.EmergencyUnit)
            .Include(x => x.Telemetries.OrderByDescending(t => t.RecordedAt).Take(10))
            .FirstOrDefaultAsync(x => x.Id == id);

        if (vehicle == null)
        {
            return NotFound();
        }

        return View(vehicle);
    }

    [Authorize(Roles = "Admin,Manager")]
    public async Task<IActionResult> Create()
    {
        await LoadUnitsAsync();
        return View(new Vehicle());
    }

    [HttpPost]
    [Authorize(Roles = "Admin,Manager")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Vehicle model)
    {
        if (!ModelState.IsValid)
        {
            await LoadUnitsAsync();
            return View(model);
        }

        model.LastTelemetryAt = DateTime.UtcNow;

        _context.Vehicles.Add(model);
        await _context.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }

    [Authorize(Roles = "Admin,Manager")]
    public async Task<IActionResult> Edit(int id)
    {
        var vehicle = await _context.Vehicles.FindAsync(id);

        if (vehicle == null)
        {
            return NotFound();
        }

        await LoadUnitsAsync();
        return View(vehicle);
    }

    [HttpPost]
    [Authorize(Roles = "Admin,Manager")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Vehicle model)
    {
        if (id != model.Id)
        {
            return BadRequest();
        }

        if (!ModelState.IsValid)
        {
            await LoadUnitsAsync();
            return View(model);
        }

        _context.Vehicles.Update(model);
        await _context.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }

    [Authorize(Roles = "Admin,Manager")]
    public async Task<IActionResult> Delete(int id)
    {
        var vehicle = await _context.Vehicles
            .Include(x => x.EmergencyUnit)
            .FirstOrDefaultAsync(x => x.Id == id);

        if (vehicle == null)
        {
            return NotFound();
        }

        return View(vehicle);
    }

    [HttpPost, ActionName("Delete")]
    [Authorize(Roles = "Admin,Manager")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var vehicle = await _context.Vehicles
            .Include(x => x.DispatchAssignments)
            .FirstOrDefaultAsync(x => x.Id == id);

        if (vehicle == null)
        {
            return NotFound();
        }

        if (vehicle.DispatchAssignments.Any())
        {
            ModelState.AddModelError(string.Empty, "Машину не можна видалити, бо вона вже використовується в диспетчеризації.");
            return View(vehicle);
        }

        _context.Vehicles.Remove(vehicle);
        await _context.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [Authorize(Roles = "Admin,Manager,Dispatcher")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ChangeStatus(int id, VehicleStatus status)
    {
        var vehicle = await _context.Vehicles.FindAsync(id);

        if (vehicle == null)
        {
            return NotFound();
        }

        vehicle.Status = status;
        await _context.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }

    private async Task LoadUnitsAsync()
    {
        ViewBag.EmergencyUnits = new SelectList(
            await _context.EmergencyUnits
                .Where(x => x.IsActive)
                .OrderBy(x => x.Name)
                .ToListAsync(),
            "Id",
            "Name"
        );
    }
}