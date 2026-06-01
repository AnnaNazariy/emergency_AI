using System.ComponentModel.DataAnnotations;

namespace EmergencyDispatchSystem.Models;

public class EmergencyUnit
{
    public int Id { get; set; }

    [Required]
    [Display(Name = "Назва підрозділу")]
    public string Name { get; set; } = string.Empty;

    [Display(Name = "Тип підрозділу")]
    public UnitType UnitType { get; set; }

    [Display(Name = "Адреса")]
    public string Address { get; set; } = string.Empty;

    [Display(Name = "Широта")]
    public double Latitude { get; set; }

    [Display(Name = "Довгота")]
    public double Longitude { get; set; }

    [Display(Name = "Активний")]
    public bool IsActive { get; set; } = true;

    public ICollection<Vehicle> Vehicles { get; set; } = new List<Vehicle>();

    public ICollection<Crew> Crews { get; set; } = new List<Crew>();
}