using System.Globalization;
using System.Net.Http.Json;
using UKEN_HACKATHON.Models;

namespace UKEN_HACKATHON.Services;

// jakosc powietrza, bez klucza
public class PowietrzeSerwis
{
    private readonly HttpClient _http = new()
    {
        BaseAddress = new Uri("https://air-quality-api.open-meteo.com/"),
        Timeout = TimeSpan.FromSeconds(10),
    };

    public Task<OdpowiedzPowietrze?> PobierzAsync(double szerokosc, double dlugosc, CancellationToken ct = default)
    {
        var adres = string.Create(CultureInfo.InvariantCulture,
            $"v1/air-quality?latitude={szerokosc}&longitude={dlugosc}&current=pm10,pm2_5,european_aqi,uv_index&timezone=auto");
        return _http.GetFromJsonAsync<OdpowiedzPowietrze>(adres, ct);
    }
}
