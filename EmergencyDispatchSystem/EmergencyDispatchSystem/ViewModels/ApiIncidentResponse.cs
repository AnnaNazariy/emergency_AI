namespace EmergencyDispatchSystem.ViewModels;

public class ApiIncidentResponse
{
    public int IncidentId { get; set; }

    public string Transcript { get; set; } = string.Empty;

    public string EventType { get; set; } = string.Empty;

    public string EventTypeUk { get; set; } = string.Empty;

    public string UrgencyLevel { get; set; } = string.Empty;

    public double Confidence { get; set; }

    public string? DetectedAddress { get; set; }

    public string? Warning { get; set; }

    public string Status { get; set; } = string.Empty;

    public string Source { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; }
}