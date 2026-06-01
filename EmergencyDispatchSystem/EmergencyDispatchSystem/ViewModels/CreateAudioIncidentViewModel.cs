using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace EmergencyDispatchSystem.ViewModels;

public class CreateAudioIncidentViewModel
{
    [Required(ErrorMessage = "Оберіть аудіофайл.")]
    [Display(Name = "Аудіофайл")]
    public IFormFile? AudioFile { get; set; }
}