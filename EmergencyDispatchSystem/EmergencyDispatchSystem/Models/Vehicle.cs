using System.ComponentModel.DataAnnotations;

namespace EmergencyDispatchSystem.Models;

public class Vehicle
{
    public int Id { get; set; }

    [Required]
    [Display(Name = "Назва")]
    public string Name { get; set; } = string.Empty;

    [Required]
    [Display(Name = "Номер")]
    public string PlateNumber { get; set; } = string.Empty;

    [Display(Name = "Тип машини")]
    public UnitType VehicleType { get; set; }

    [Display(Name = "Статус")]
    public VehicleStatus Status { get; set; } = VehicleStatus.Available;

    [Display(Name = "Широта")]
    public double? CurrentLatitude { get; set; }

    [Display(Name = "Довгота")]
    public double? CurrentLongitude { get; set; }

    [Display(Name = "Останнє оновлення")]
    public DateTime? LastTelemetryAt { get; set; }

    public int EmergencyUnitId { get; set; }

    public EmergencyUnit? EmergencyUnit { get; set; }

    public ICollection<VehicleTelemetry> Telemetries { get; set; } = new List<VehicleTelemetry>();

    public ICollection<DispatchAssignment> DispatchAssignments { get; set; } = new List<DispatchAssignment>();
}