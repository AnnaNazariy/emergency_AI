namespace EmergencyDispatchSystem.ViewModels;

public class AiHealthViewModel
{
    public bool IsAvailable { get; set; }

    public string Status { get; set; } = "unavailable";

    public string Service { get; set; } = "Emergency AI Service";

    public string? Error { get; set; }
}