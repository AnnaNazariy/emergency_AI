namespace EmergencyDispatchSystem.ViewModels;

public class AiClassesViewModel
{
    public Dictionary<string, string> Event_Types { get; set; } = new();

    public List<string> Urgency_Levels { get; set; } = new();
}