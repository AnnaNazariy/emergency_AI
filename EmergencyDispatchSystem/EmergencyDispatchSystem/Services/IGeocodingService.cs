namespace EmergencyDispatchSystem.Services;

public interface IGeocodingService
{
    Task<(double? Latitude, double? Longitude, string? Error)> GeocodeAsync(
        string? address,
        string? city,
        string? region,
        string? country);
}