using EmergencyDispatchSystem.Data;
using EmergencyDispatchSystem.Models;
using EmergencyDispatchSystem.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EmergencyDispatchSystem.Controllers.Api;

[ApiController]
[Route("api/vehicles")]
public class VehicleTelemetryApiController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public VehicleTelemetryApiController(ApplicationDbContext context)
    {
        _context = context;
    }

    [HttpPost("telemetry")]
    public async Task<IActionResult> ReceiveTelemetry(VehicleTelemetryRequest request)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        var vehicle = await _context.Vehicles
            .FirstOrDefaultAsync(x => x.Id == request.VehicleId);

        if (vehicle == null)
        {
            return NotFound(new
            {
                message = "Машину не знайдено."
            });
        }

        var recordedAt = request.RecordedAt ?? DateTime.UtcNow;

        var telemetry = new VehicleTelemetry
        {
            VehicleId = vehicle.Id,
            Latitude = request.Latitude,
            Longitude = request.Longitude,
            SpeedKmh = request.SpeedKmh,
            VehicleStatus = request.Status,
            RecordedAt = recordedAt
        };

        _context.VehicleTelemetries.Add(telemetry);

        vehicle.CurrentLatitude = request.Latitude;
        vehicle.CurrentLongitude = request.Longitude;
        vehicle.Status = request.Status;
        vehicle.LastTelemetryAt = recordedAt;

        await _context.SaveChangesAsync();

        return Ok(new
        {
            success = true,
            message = "Телеметрію прийнято.",
            telemetryId = telemetry.Id,
            vehicleId = vehicle.Id,
            recordedAt
        });
    }

    [HttpGet("{vehicleId:int}/telemetry")]
    public async Task<IActionResult> GetTelemetry(
        int vehicleId,
        DateTime? from,
        DateTime? to)
    {
        var vehicle = await _context.Vehicles
            .FirstOrDefaultAsync(x => x.Id == vehicleId);

        if (vehicle == null)
        {
            return NotFound(new
            {
                message = "Машину не знайдено."
            });
        }

        var fromDate = from ?? DateTime.UtcNow.AddHours(-24);
        var toDate = to ?? DateTime.UtcNow;

        var items = await _context.VehicleTelemetries
            .Where(x =>
                x.VehicleId == vehicleId &&
                x.RecordedAt >= fromDate &&
                x.RecordedAt <= toDate)
            .OrderByDescending(x => x.RecordedAt)
            .Select(x => new VehicleTelemetryResponse
            {
                Id = x.Id,
                VehicleId = vehicle.Id,
                VehicleName = vehicle.Name,
                PlateNumber = vehicle.PlateNumber,
                Latitude = x.Latitude,
                Longitude = x.Longitude,
                SpeedKmh = x.SpeedKmh,
                Status = x.VehicleStatus.ToString(),
                RecordedAt = x.RecordedAt
            })
            .ToListAsync();

        return Ok(new
        {
            vehicleId = vehicle.Id,
            vehicleName = vehicle.Name,
            plateNumber = vehicle.PlateNumber,
            from = fromDate,
            to = toDate,
            count = items.Count,
            items
        });
    }

    [HttpGet("telemetry/latest")]
    public async Task<IActionResult> GetLatestTelemetry()
    {
        var vehicles = await _context.Vehicles
            .Include(x => x.EmergencyUnit)
            .OrderBy(x => x.Name)
            .Select(x => new
            {
                vehicleId = x.Id,
                x.Name,
                x.PlateNumber,
                x.VehicleType,
                x.Status,
                x.CurrentLatitude,
                x.CurrentLongitude,
                x.LastTelemetryAt,
                emergencyUnit = x.EmergencyUnit != null ? x.EmergencyUnit.Name : null
            })
            .ToListAsync();

        return Ok(vehicles);
    }
}