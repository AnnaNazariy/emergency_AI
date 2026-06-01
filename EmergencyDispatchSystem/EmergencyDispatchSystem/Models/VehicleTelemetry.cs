using System.ComponentModel.DataAnnotations;

namespace EmergencyDispatchSystem.Models;

public class VehicleTelemetry
{
    public int Id { get; set; }

    public int VehicleId { get; set; }

    public Vehicle? Vehicle { get; set; }

    [Display(Name = "Широта")]
    public double Latitude { get; set; }

    [Display(Name = "Довгота")]
    public double Longitude { get; set; }

    [Display(Name = "Швидкість, км/год")]
    public double SpeedKmh { get; set; }

    [Display(Name = "Статус машини")]
    public VehicleStatus VehicleStatus { get; set; }

    [Display(Name = "Час телеметрії")]
    public DateTime RecordedAt { get; set; } = DateTime.UtcNow;
}