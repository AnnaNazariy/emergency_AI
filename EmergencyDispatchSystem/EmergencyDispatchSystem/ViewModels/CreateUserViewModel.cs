using System.ComponentModel.DataAnnotations;

namespace EmergencyDispatchSystem.ViewModels;

public class CreateUserViewModel
{
    [Required]
    [Display(Name = "ПІБ")]
    public string FullName { get; set; } = string.Empty;

    [Required]
    [EmailAddress]
    [Display(Name = "Email")]
    public string Email { get; set; } = string.Empty;

    [Required]
    [DataType(DataType.Password)]
    [Display(Name = "Пароль")]
    public string Password { get; set; } = string.Empty;

    [Required]
    [Display(Name = "Роль")]
    public string Role { get; set; } = "Dispatcher";
}