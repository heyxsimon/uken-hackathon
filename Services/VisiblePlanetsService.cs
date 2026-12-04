using System.Globalization;
using System.Net.Http.Json;
using UKEN_HACKATHON.Models;

namespace UKEN_HACKATHON.Services;

/// <summary>Visible Planets API (https://visibleplanets.dev) – bez klucza API.</summary>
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
