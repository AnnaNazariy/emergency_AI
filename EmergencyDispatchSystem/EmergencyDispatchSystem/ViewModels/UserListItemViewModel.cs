namespace EmergencyDispatchSystem.ViewModels;

public class UserListItemViewModel
{
    public string Id { get; set; } = string.Empty;

    public string FullName { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;

    public List<string> Roles { get; set; } = new();

    public bool IsBlocked { get; set; }

    public DateTime CreatedAt { get; set; }
}