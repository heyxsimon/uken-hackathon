using System.Globalization;
using System.Net.Http.Json;
using UKEN_HACKATHON.Models;

namespace UKEN_HACKATHON.Services;

// visible planets, bez klucza
public class VisiblePlanetsService
{
    private readonly HttpClient _http;

    public VisiblePlanetsService(HttpClient http) => _http = http;

    public async Task<VisiblePlanetsResponse?> GetAsync(double latitude, double longitude, CancellationToken ct = default)
    {
        var url = string.Create(CultureInfo.InvariantCulture,
            $"https://api.visibleplanets.dev/v3?latitude={latitude}&longitude={longitude}");
        return await _http.GetFromJsonAsync<VisiblePlanetsResponse>(url, ct);
    }
}
