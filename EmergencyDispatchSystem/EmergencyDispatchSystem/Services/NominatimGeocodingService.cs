using System.Globalization;
using System.Net.Http.Headers;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace EmergencyDispatchSystem.Services;

public class NominatimGeocodingService : IGeocodingService
{
    private readonly HttpClient _httpClient;

    public NominatimGeocodingService(HttpClient httpClient)
    {
        _httpClient = httpClient;

        _httpClient.BaseAddress = new Uri("https://nominatim.openstreetmap.org/");
        _httpClient.DefaultRequestHeaders.UserAgent.Clear();
        _httpClient.DefaultRequestHeaders.UserAgent.Add(
            new ProductInfoHeaderValue("EmergencyDispatchSystem", "1.0")
        );
    }

    public async Task<(double? Latitude, double? Longitude, string? Error)> GeocodeAsync(
        string? address,
        string? city,
        string? region,
        string? country)
    {
        if (string.IsNullOrWhiteSpace(address))
        {
            return (null, null, "Адресу не вказано.");
        }

        var variants = BuildAddressVariants(address, city, region, country);

        foreach (var variant in variants)
        {
            var result = await TryGeocodeAsync(variant);

            if (result.Latitude.HasValue && result.Longitude.HasValue)
            {
                return result;
            }

            await Task.Delay(1000);
        }

        return (null, null, $"Координати за адресою не знайдено. Запит: {variants.FirstOrDefault()}");
    }

    private async Task<(double? Latitude, double? Longitude, string? Error)> TryGeocodeAsync(string address)
    {
        var query = Uri.EscapeDataString(address);
        var url = $"search?q={query}&format=json&limit=1&addressdetails=1";

        try
        {
            var response = await _httpClient.GetAsync(url);

            if (!response.IsSuccessStatusCode)
            {
                return (null, null, $"Помилка геокодування: {response.StatusCode}");
            }

            var json = await response.Content.ReadAsStringAsync();

            var items = JsonSerializer.Deserialize<List<NominatimResult>>(
                json,
                new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });

            var first = items?.FirstOrDefault();

            if (first == null)
            {
                return (null, null, "Координати не знайдено.");
            }

            if (!double.TryParse(first.Lat, NumberStyles.Any, CultureInfo.InvariantCulture, out var lat) ||
                !double.TryParse(first.Lon, NumberStyles.Any, CultureInfo.InvariantCulture, out var lon))
            {
                return (null, null, "Не вдалося прочитати координати.");
            }

            return (lat, lon, null);
        }
        catch (Exception ex)
        {
            return (null, null, ex.Message);
        }
    }

    private static List<string> BuildAddressVariants(
        string address,
        string? city,
        string? region,
        string? country)
    {
        var normalized = NormalizeAddress(address);
        var withoutHouseNumber = RemoveHouseNumber(normalized);
        var withoutStreetWord = RemoveStreetWord(withoutHouseNumber);

        var variants = new List<string>
        {
            AddLocationInfo(normalized, city, region, country),
            AddLocationInfo(withoutHouseNumber, city, region, country),
            AddLocationInfo(withoutStreetWord, city, region, country)
        };

        return variants
            .Where(x => !string.IsNullOrWhiteSpace(x))
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList();
    }

    private static string NormalizeAddress(string address)
    {
        var cleaned = address.Trim();

        cleaned = cleaned
            .Replace("На вулиці", "вулиця", StringComparison.OrdinalIgnoreCase)
            .Replace("на вулиці", "вулиця", StringComparison.OrdinalIgnoreCase)
            .Replace("На вул.", "вулиця", StringComparison.OrdinalIgnoreCase)
            .Replace("на вул.", "вулиця", StringComparison.OrdinalIgnoreCase)
            .Replace("вул.", "вулиця", StringComparison.OrdinalIgnoreCase)
            .Replace("вулиці", "вулиця", StringComparison.OrdinalIgnoreCase)
            .Replace("проспекті", "проспект", StringComparison.OrdinalIgnoreCase)
            .Replace("просп.", "проспект", StringComparison.OrdinalIgnoreCase)
            .Replace("площі", "площа", StringComparison.OrdinalIgnoreCase)
            .Replace("біля", "", StringComparison.OrdinalIgnoreCase)
            .Replace("поруч з", "", StringComparison.OrdinalIgnoreCase)
            .Replace("поблизу", "", StringComparison.OrdinalIgnoreCase);

        cleaned = cleaned
            .Replace("Головній", "Головна", StringComparison.OrdinalIgnoreCase)
            .Replace("Руській", "Руська", StringComparison.OrdinalIgnoreCase)
            .Replace("Заводській", "Заводська", StringComparison.OrdinalIgnoreCase)
            .Replace("Заводський", "Заводська", StringComparison.OrdinalIgnoreCase)
            .Replace("Хотинській", "Хотинська", StringComparison.OrdinalIgnoreCase)
            .Replace("Сторожинецькій", "Сторожинецька", StringComparison.OrdinalIgnoreCase)
            .Replace("Південно-Кільцевій", "Південно-Кільцева", StringComparison.OrdinalIgnoreCase)
            .Replace("Калинівській", "Калинівська", StringComparison.OrdinalIgnoreCase)
            .Replace("Коломийській", "Коломийська", StringComparison.OrdinalIgnoreCase);

        cleaned = Regex.Replace(cleaned, @"\s+", " ");
        return cleaned.Trim(' ', ',', '.', ':', ';');
    }

    private static string RemoveHouseNumber(string address)
    {
        var result = Regex.Replace(address, @"\s+\d+[А-Яа-яA-Za-z]?$", "");
        return result.Trim(' ', ',', '.', ':', ';');
    }

    private static string RemoveStreetWord(string address)
    {
        var result = address
            .Replace("вулиця", "", StringComparison.OrdinalIgnoreCase)
            .Replace("проспект", "", StringComparison.OrdinalIgnoreCase)
            .Replace("площа", "", StringComparison.OrdinalIgnoreCase);

        result = Regex.Replace(result, @"\s+", " ");
        return result.Trim(' ', ',', '.', ':', ';');
    }

    private static string AddLocationInfo(
        string address,
        string? city,
        string? region,
        string? country)
    {
        if (string.IsNullOrWhiteSpace(address))
        {
            return string.Empty;
        }

        var parts = new List<string>
        {
            address
        };

        if (!string.IsNullOrWhiteSpace(city) &&
            !address.Contains(city, StringComparison.OrdinalIgnoreCase))
        {
            parts.Add(city);
        }

        if (!string.IsNullOrWhiteSpace(region) &&
            !address.Contains(region, StringComparison.OrdinalIgnoreCase))
        {
            parts.Add(region);
        }

        if (!string.IsNullOrWhiteSpace(country) &&
            !address.Contains(country, StringComparison.OrdinalIgnoreCase))
        {
            parts.Add(country);
        }

        return string.Join(", ", parts);
    }

    private class NominatimResult
    {
        public string Lat { get; set; } = string.Empty;

        public string Lon { get; set; } = string.Empty;

        public string Display_Name { get; set; } = string.Empty;
    }
}