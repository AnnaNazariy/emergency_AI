using System.ComponentModel.DataAnnotations;
using EmergencyDispatchSystem.Models;

namespace EmergencyDispatchSystem.ViewModels;

public class VehicleTelemetryRequest
{
    [Required]
    public int VehicleId { get; set; }

    [Range(-90, 90)]
    public double Latitude { get; set; }

    [Range(-180, 180)]
    public double Longitude { get; set; }

    [Range(0, 250)]
    public double SpeedKmh { get; set; }

    public VehicleStatus Status { get; set; } = VehicleStatus.Available;

    public DateTime? RecordedAt { get; set; }
}