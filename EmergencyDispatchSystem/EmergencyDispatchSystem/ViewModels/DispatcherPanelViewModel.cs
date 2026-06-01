using EmergencyDispatchSystem.Models;

namespace EmergencyDispatchSystem.ViewModels;

public class DispatcherPanelViewModel
{
    public List<Incident> NewIncidents { get; set; } = new();

    public List<Incident> CriticalIncidents { get; set; } = new();

    public List<DispatchAssignment> ActiveAssignments { get; set; } = new();

    public List<Vehicle> AvailableVehicles { get; set; } = new();

    public List<Vehicle> BusyVehicles { get; set; } = new();

    public int TotalNewIncidents { get; set; }

    public int TotalActiveAssignments { get; set; }

    public int TotalAvailableVehicles { get; set; }

    public int TotalCriticalIncidents { get; set; }
}