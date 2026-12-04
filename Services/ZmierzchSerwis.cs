using System.Net.Http.Json;
using UKEN_HACKATHON.Models;

namespace UKEN_HACKATHON.Services;

// zmierzchy, bez klucza
public class ZmierzchSerwis
{
    // krakow, czas w utc
    private const string Adres = "json?lat=50.06&lng=19.94&formatted=0";

    private readonly HttpClient _http = new()
    {
        BaseAddress = new Uri("https://api.sunrise-sunset.org/"),
        Timeout = TimeSpan.FromSeconds(10),
    };

    public Task<OdpowiedzZmierzch?> PobierzAsync(CancellationToken ct = default) =>
        _http.GetFromJsonAsync<OdpowiedzZmierzch>(Adres, ct);
}
