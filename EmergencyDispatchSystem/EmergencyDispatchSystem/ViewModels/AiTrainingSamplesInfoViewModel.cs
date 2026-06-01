namespace EmergencyDispatchSystem.ViewModels;

public class AiTrainingSamplesInfoViewModel
{
    public int Real_Samples_Count { get; set; }

    public Dictionary<string, int> Event_Type_Counts { get; set; } = new();

    public Dictionary<string, int> Urgency_Level_Counts { get; set; } = new();
}