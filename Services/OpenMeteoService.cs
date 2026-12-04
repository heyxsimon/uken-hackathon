using System.Globalization;
using System.Net.Http.Json;
using UKEN_HACKATHON.Models;

namespace UKEN_HACKATHON.Services;

// open-meteo, bez klucza
public class OpenMeteoService
{
    private readonly HttpClient _http;

    public OpenMeteoService(HttpClient http) => _http = http;

    public async Task<PogodaTeraz?> GetCurrentAsync(double latitude, double longitude, CancellationToken ct = default)
    {
        var url = string.Create(CultureInfo.InvariantCulture,
            $"https://api.open-meteo.com/v1/forecast?latitude={latitude}&longitude={longitude}&current=temperature_2m,cloud_cover,is_day,wind_speed_10m&timezone=auto");
        var result = await _http.GetFromJsonAsync<OdpowiedzPogoda>(url, ct);
        return result?.Teraz;
    }
}
