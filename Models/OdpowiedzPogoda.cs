using System.Text.Json.Serialization;

namespace UKEN_HACKATHON.Models;

// odpowiedz open meteo
public record OdpowiedzPogoda(
    [property: JsonPropertyName("current")] PogodaTeraz? Teraz);

// biezaca pogoda
public record PogodaTeraz(
    [property: JsonPropertyName("time")] string? Czas,
    [property: JsonPropertyName("temperature_2m")] double? Temperatura,
    [property: JsonPropertyName("cloud_cover")] int? Zachmurzenie,
    [property: JsonPropertyName("is_day")] int? Dzien,
    [property: JsonPropertyName("wind_speed_10m")] double? Wiatr
);
