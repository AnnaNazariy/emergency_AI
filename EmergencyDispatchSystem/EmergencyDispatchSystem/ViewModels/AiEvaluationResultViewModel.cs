namespace EmergencyDispatchSystem.ViewModels;

public class AiEvaluationResultViewModel
{
    public string Mode { get; set; } = string.Empty;

    public int Total_Samples { get; set; }

    public double Event_Type_Accuracy { get; set; }

    public double Urgency_Level_Accuracy { get; set; }

    public double Overall_Accuracy { get; set; }

    public double Address_Detection_Rate { get; set; }

    public int Event_Correct { get; set; }

    public int Urgency_Correct { get; set; }

    public int Full_Correct { get; set; }

    public int Address_Detected { get; set; }

    public List<AiEvaluationDetailViewModel> Details { get; set; } = new();
}