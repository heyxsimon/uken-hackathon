using System.Globalization;
using System.Net.Http.Json;
using UKEN_HACKATHON.Models;

namespace UKEN_HACKATHON.Services;

// warunki nieba, bez klucza
public class WarunkiSerwis
{
    private readonly HttpClient _http = new()
    {
        BaseAddress = new Uri("https://api.open-meteo.com/"),
        Timeout = TimeSpan.FromSeconds(10),
    };

    public Task<OdpowiedzWarunki?> PobierzAsync(double szerokosc, double dlugosc, CancellationToken ct = default)
    {
        var adres = string.Create(CultureInfo.InvariantCulture,
            $"v1/forecast?latitude={szerokosc}&longitude={dlugosc}&current=cloud_cover,visibility,relative_humidity_2m,is_day&timezone=auto");
        return _http.GetFromJsonAsync<OdpowiedzWarunki>(adres, ct);
    }
}
