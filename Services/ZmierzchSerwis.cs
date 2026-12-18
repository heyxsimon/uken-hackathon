using System.Globalization;
using System.Net.Http.Json;
using UKEN_HACKATHON.Models;

namespace UKEN_HACKATHON.Services;

// zmierzchy, bez klucza
public class ZmierzchSerwis
{
    private readonly HttpClient _http = new()
    {
        BaseAddress = new Uri("https://api.sunrise-sunset.org/"),
        Timeout = TimeSpan.FromSeconds(10),
    };

    // czas w utc
    public Task<OdpowiedzZmierzch?> PobierzAsync(double szerokosc, double dlugosc, CancellationToken ct = default)
    {
        var adres = string.Create(CultureInfo.InvariantCulture,
            $"json?lat={szerokosc}&lng={dlugosc}&formatted=0");
        return _http.GetFromJsonAsync<OdpowiedzZmierzch>(adres, ct);
    }
}
