using System.Net.Http.Json;
using UKEN_HACKATHON.Models;

namespace UKEN_HACKATHON.Services;

// warunki nieba, bez klucza
public class WarunkiSerwis
{
    // krakow, srodek miasta
    private const string Adres =
        "v1/forecast?latitude=50.06&longitude=19.94&current=cloud_cover,visibility,relative_humidity_2m,is_day&timezone=Europe/Warsaw";

    private readonly HttpClient _http = new()
    {
        BaseAddress = new Uri("https://api.open-meteo.com/"),
        Timeout = TimeSpan.FromSeconds(10),
    };

    public Task<OdpowiedzWarunki?> PobierzAsync(CancellationToken ct = default) =>
        _http.GetFromJsonAsync<OdpowiedzWarunki>(Adres, ct);
}
