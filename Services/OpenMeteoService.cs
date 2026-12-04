using System.Globalization;
using System.Net.Http.Json;
using UKEN_HACKATHON.Models;

namespace UKEN_HACKATHON.Services;

/// <summary>Open-Meteo (https://open-meteo.com) – bez klucza API.</summary>
public class OpenMeteoService
{
    private readonly HttpClient _http;

    public OpenMeteoService(HttpClient http) => _http = http;

    public async Task<CurrentWeather?> GetCurrentAsync(double latitude, double longitude, CancellationToken ct = default)
    {
        var url = string.Create(CultureInfo.InvariantCulture,
            $"https://api.open-meteo.com/v1/forecast?latitude={latitude}&longitude={longitude}&current=temperature_2m,cloud_cover,is_day,weather_code,wind_speed_10m");
        var result = await _http.GetFromJsonAsync<OpenMeteoResponse>(url, ct);
        return result?.Current;
    }
}
