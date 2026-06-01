namespace EmergencyDispatchSystem.ViewModels;

public class AiTrainingStatusViewModel
{
    public bool Is_Training { get; set; }

    public string? Last_Started_At { get; set; }

    public string? Last_Finished_At { get; set; }

    public string? Last_Error { get; set; }

    public string Message { get; set; } = string.Empty;
}