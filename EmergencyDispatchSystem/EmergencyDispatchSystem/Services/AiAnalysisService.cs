using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using EmergencyDispatchSystem.Data;
using EmergencyDispatchSystem.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace EmergencyDispatchSystem.Services;

public class AiAnalysisService : IAiAnalysisService
{
    private readonly ApplicationDbContext _context;
    private readonly HttpClient _httpClient;

    private readonly JsonSerializerOptions _jsonOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    public AiAnalysisService(ApplicationDbContext context, HttpClient httpClient)
    {
        _context = context;
        _httpClient = httpClient;
    }

    public async Task<(AiAnalysisResultDto? Result, string? Error)> AnalyzeTextAsync(string text)
    {
        try
        {
            var baseUrl = await GetAiBaseUrlAsync();

            var request = new
            {
                text
            };

            var response = await _httpClient.PostAsJsonAsync($"{baseUrl}/analyze-text", request);

            if (!response.IsSuccessStatusCode)
            {
                var error = await response.Content.ReadAsStringAsync();
                return (null, error);
            }

            var result = await response.Content.ReadFromJsonAsync<AiAnalysisResultDto>(_jsonOptions);
            return (result, null);
        }
        catch (Exception ex)
        {
            return (null, ex.Message);
        }
    }

    public async Task<(AiAnalysisResultDto? Result, string? Error)> AnalyzeCallAsync(IFormFile file)
    {
        try
        {
            var baseUrl = await GetAiBaseUrlAsync();

            await using var stream = file.OpenReadStream();

            using var content = new MultipartFormDataContent();

            var fileContent = new StreamContent(stream);
            fileContent.Headers.ContentType = new MediaTypeHeaderValue(
                string.IsNullOrWhiteSpace(file.ContentType)
                    ? "application/octet-stream"
                    : file.ContentType
            );

            content.Add(fileContent, "file", file.FileName);

            var response = await _httpClient.PostAsync($"{baseUrl}/analyze-call", content);

            if (!response.IsSuccessStatusCode)
            {
                var error = await response.Content.ReadAsStringAsync();
                return (null, error);
            }

            var result = await response.Content.ReadFromJsonAsync<AiAnalysisResultDto>(_jsonOptions);
            return (result, null);
        }
        catch (Exception ex)
        {
            return (null, ex.Message);
        }
    }

    private async Task<string> GetAiBaseUrlAsync()
    {
        var settings = await _context.SystemSettings.FirstAsync();
        return settings.AiServiceBaseUrl.TrimEnd('/');
    }
}