using EmergencyDispatchSystem.Models;

namespace EmergencyDispatchSystem.ViewModels;

public class IncidentsIndexViewModel
{
    public List<Incident> Items { get; set; } = new();

    public string? Search { get; set; }
    public string? EventType { get; set; }
    public UrgencyLevel? UrgencyLevel { get; set; }
    public IncidentStatus? Status { get; set; }
    public IncidentSource? Source { get; set; }

    public string SortBy { get; set; } = "created";
    public string SortOrder { get; set; } = "desc";

    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 10;
    public int TotalItems { get; set; }

    public int TotalPages => (int)Math.Ceiling((double)TotalItems / PageSize);
}