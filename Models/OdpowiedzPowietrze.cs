using System.Text.Json.Serialization;

namespace UKEN_HACKATHON.Models;

// odpowiedz open meteo powietrze
public record OdpowiedzPowietrze(
    [property: JsonPropertyName("current")] PowietrzeTeraz? Teraz);

// biezaca jakosc powietrza
public record PowietrzeTeraz(
    [property: JsonPropertyName("time")] string? Czas,
    [property: JsonPropertyName("pm10")] double? Pm10,
    [property: JsonPropertyName("pm2_5")] double? Pm25,
    [property: JsonPropertyName("european_aqi")] int? Indeks,
    [property: JsonPropertyName("uv_index")] double? Uv
);
