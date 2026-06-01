namespace EmergencyDispatchSystem.ViewModels;

public class AiAnalysisResultDto
{
    public string Transcript { get; set; } = string.Empty;

    public string Event_Type { get; set; } = string.Empty;

    public string Event_Type_Uk { get; set; } = string.Empty;

    public string Urgency_Level { get; set; } = string.Empty;

    public double Confidence { get; set; }

    public string? Detected_Address { get; set; }

    public List<string> Urgency_Reasons { get; set; } = new();

    public string Classifier_Type { get; set; } = string.Empty;

    public string? Warning { get; set; }
}