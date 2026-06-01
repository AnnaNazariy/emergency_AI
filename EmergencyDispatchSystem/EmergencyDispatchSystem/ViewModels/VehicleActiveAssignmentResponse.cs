namespace EmergencyDispatchSystem.ViewModels;

public class VehicleActiveAssignmentResponse
{
    public bool HasActiveAssignment { get; set; }

    public int? AssignmentId { get; set; }

    public string? AssignmentStatus { get; set; }

    public int? IncidentId { get; set; }

    public string? IncidentType { get; set; }

    public string? UrgencyLevel { get; set; }

    public string? Address { get; set; }

    public double? Latitude { get; set; }

    public double? Longitude { get; set; }

    public string? Transcript { get; set; }

    public string? EmergencyUnit { get; set; }

    public string? Vehicle { get; set; }

    public string? Crew { get; set; }

    public double? DistanceKm { get; set; }

    public DateTime? CreatedAt { get; set; }
}