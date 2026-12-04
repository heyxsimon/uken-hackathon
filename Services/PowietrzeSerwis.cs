using System.Net.Http.Json;
using UKEN_HACKATHON.Models;

namespace UKEN_HACKATHON.Services;

// jakosc powietrza, bez klucza
public class PowietrzeSerwis
{
    // krakow, al. krasinskiego
    private const string Adres =
        "v1/air-quality?latitude=50.06&longitude=19.94&current=pm10,pm2_5,european_aqi,uv_index&timezone=Europe/Warsaw";

    private readonly HttpClient _http = new()
    {
        BaseAddress = new Uri("https://air-quality-api.open-meteo.com/"),
        Timeout = TimeSpan.FromSeconds(10),
    };

    public Task<OdpowiedzPowietrze?> PobierzAsync(CancellationToken ct = default) =>
        _http.GetFromJsonAsync<OdpowiedzPowietrze>(Adres, ct);
}
