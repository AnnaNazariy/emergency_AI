using EmergencyDispatchSystem.Data;
using EmergencyDispatchSystem.Models;
using EmergencyDispatchSystem.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EmergencyDispatchSystem.Controllers.Api;

[ApiController]
[Route("api/vehicle-dispatch")]
public class VehicleDispatchApiController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public VehicleDispatchApiController(ApplicationDbContext context)
    {
        _context = context;
    }

    [HttpGet("active/{vehicleId:int}")]
    public async Task<IActionResult> GetActiveAssignment(int vehicleId)
    {
        var vehicleExists = await _context.Vehicles.AnyAsync(x => x.Id == vehicleId);

        if (!vehicleExists)
        {
            return NotFound(new
            {
                message = "Машину не знайдено."
            });
        }

        var assignment = await _context.DispatchAssignments
            .Include(x => x.Incident)
            .Include(x => x.EmergencyUnit)
            .Include(x => x.Vehicle)
            .Include(x => x.Crew)
            .Where(x =>
                x.VehicleId == vehicleId &&
                x.Status != AssignmentStatus.Completed &&
                x.Status != AssignmentStatus.Cancelled)
            .OrderByDescending(x => x.CreatedAt)
            .FirstOrDefaultAsync();

        if (assignment == null)
        {
            return Ok(new VehicleActiveAssignmentResponse
            {
                HasActiveAssignment = false
            });
        }

        return Ok(new VehicleActiveAssignmentResponse
        {
            HasActiveAssignment = true,
            AssignmentId = assignment.Id,
            AssignmentStatus = assignment.Status.ToString(),
            IncidentId = assignment.IncidentId,
            IncidentType = assignment.Incident?.EventTypeUk,
            UrgencyLevel = assignment.Incident?.UrgencyLevel.ToString(),
            Address = assignment.Incident?.DetectedAddress,
            Latitude = assignment.Incident?.Latitude,
            Longitude = assignment.Incident?.Longitude,
            Transcript = assignment.Incident?.Transcript,
            EmergencyUnit = assignment.EmergencyUnit?.Name,
            Vehicle = assignment.Vehicle?.Name,
            Crew = assignment.Crew?.Name,
            DistanceKm = assignment.DistanceKm,
            CreatedAt = assignment.CreatedAt
        });
    }

    [HttpPost("{assignmentId:int}/accept")]
    public async Task<IActionResult> Accept(int assignmentId)
    {
        return await ChangeStatusAsync(
            assignmentId,
            AssignmentStatus.Accepted,
            IncidentStatus.InProgress
        );
    }

    [HttpPost("{assignmentId:int}/arrived")]
    public async Task<IActionResult> Arrived(int assignmentId)
    {
        return await ChangeStatusAsync(
            assignmentId,
            AssignmentStatus.Arrived,
            IncidentStatus.InProgress
        );
    }

    [HttpPost("{assignmentId:int}/complete")]
    public async Task<IActionResult> Complete(int assignmentId)
    {
        return await ChangeStatusAsync(
            assignmentId,
            AssignmentStatus.Completed,
            IncidentStatus.Completed,
            releaseResources: true
        );
    }

    [HttpPost("{assignmentId:int}/cancel")]
    public async Task<IActionResult> Cancel(int assignmentId)
    {
        return await ChangeStatusAsync(
            assignmentId,
            AssignmentStatus.Cancelled,
            IncidentStatus.Cancelled,
            releaseResources: true
        );
    }

    private async Task<IActionResult> ChangeStatusAsync(
        int assignmentId,
        AssignmentStatus assignmentStatus,
        IncidentStatus incidentStatus,
        bool releaseResources = false)
    {
        var assignment = await _context.DispatchAssignments
            .Include(x => x.Incident)
            .Include(x => x.Vehicle)
            .Include(x => x.Crew)
            .FirstOrDefaultAsync(x => x.Id == assignmentId);

        if (assignment == null)
        {
            return NotFound(new
            {
                message = "Призначення не знайдено."
            });
        }

        if (assignment.Status == AssignmentStatus.Completed ||
            assignment.Status == AssignmentStatus.Cancelled)
        {
            return BadRequest(new
            {
                message = "Призначення вже завершене або скасоване."
            });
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

        return Ok(new
        {
            success = true,
            assignmentId = assignment.Id,
            assignmentStatus = assignment.Status.ToString(),
            incidentStatus = assignment.Incident?.Status.ToString(),
            vehicleStatus = assignment.Vehicle?.Status.ToString(),
            crewStatus = assignment.Crew?.Status.ToString()
        });
    }
}