namespace EmergencyDispatchSystem.ViewModels;

public class AiEvaluationDetailViewModel
{
    public string Text { get; set; } = string.Empty;

    public string? Detected_Address { get; set; }

    public string Expected_Event_Type { get; set; } = string.Empty;

    public string Predicted_Event_Type { get; set; } = string.Empty;

    public bool Event_Correct { get; set; }

    public string Expected_Urgency_Level { get; set; } = string.Empty;

    public string Predicted_Urgency_Level { get; set; } = string.Empty;

    public bool Urgency_Correct { get; set; }

    public bool Full_Correct { get; set; }

    public double Confidence { get; set; }

    public string Classifier_Type { get; set; } = string.Empty;
}