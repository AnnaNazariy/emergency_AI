namespace EmergencyDispatchSystem.ViewModels;

public class VehicleTelemetryResponse
{
    public int Id { get; set; }

    public int VehicleId { get; set; }

    public string VehicleName { get; set; } = string.Empty;

    public string PlateNumber { get; set; } = string.Empty;

    public double Latitude { get; set; }

    public double Longitude { get; set; }

    public double SpeedKmh { get; set; }

    public string Status { get; set; } = string.Empty;

    public DateTime RecordedAt { get; set; }
}