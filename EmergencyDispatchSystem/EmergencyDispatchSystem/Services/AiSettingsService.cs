using System.Net.Http.Json;
using EmergencyDispatchSystem.Data;
using EmergencyDispatchSystem.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace EmergencyDispatchSystem.Services;

public class AiSettingsService : IAiSettingsService
{
    private readonly ApplicationDbContext _context;
    private readonly HttpClient _httpClient;

    public AiSettingsService(ApplicationDbContext context, HttpClient httpClient)
    {
        _context = context;
        _httpClient = httpClient;
    }

    public async Task<AiHealthViewModel> CheckHealthAsync()
    {
        try
        {
            var baseUrl = await GetAiBaseUrlAsync();
            var response = await _httpClient.GetAsync($"{baseUrl}/health");

            if (!response.IsSuccessStatusCode)
            {
                return new AiHealthViewModel
                {
                    IsAvailable = false,
                    Status = "error",
                    Error = $"AI-сервіс повернув статус: {(int)response.StatusCode}"
                };
            }

            var data = await response.Content.ReadFromJsonAsync<AiHealthResponse>();

            return new AiHealthViewModel
            {
                IsAvailable = true,
                Status = data?.Status ?? "ok",
                Service = data?.Service ?? "Emergency AI Service"
            };
        }
        catch (Exception ex)
        {
            return new AiHealthViewModel
            {
                IsAvailable = false,
                Status = "unavailable",
                Error = ex.Message
            };
        }
    }

    public async Task<AiSettingsViewModel?> GetSettingsAsync()
    {
        try
        {
            var baseUrl = await GetAiBaseUrlAsync();
            return await _httpClient.GetFromJsonAsync<AiSettingsViewModel>($"{baseUrl}/settings");
        }
        catch
        {
            return null;
        }
    }

    public async Task<(bool Success, string? Error)> UpdateSettingsAsync(AiSettingsViewModel model)
    {
        try
        {
            var baseUrl = await GetAiBaseUrlAsync();

            var request = new
            {
                default_classifier_mode = model.DefaultClassifierMode,
                confidence_warning_threshold = model.ConfidenceWarningThreshold,
                address_extraction_enabled = model.AddressExtractionEnabled,
                training_api_enabled = model.TrainingApiEnabled
            };

            var response = await _httpClient.PutAsJsonAsync($"{baseUrl}/settings", request);

            if (response.IsSuccessStatusCode)
            {
                return (true, null);
            }

            var error = await response.Content.ReadAsStringAsync();
            return (false, error);
        }
        catch (Exception ex)
        {
            return (false, ex.Message);
        }
    }

    private async Task<string> GetAiBaseUrlAsync()
    {
        var settings = await _context.SystemSettings.FirstAsync();
        return settings.AiServiceBaseUrl.TrimEnd('/');
    }

    private class AiHealthResponse
    {
        public string Status { get; set; } = string.Empty;
        public string Service { get; set; } = string.Empty;
    }
}