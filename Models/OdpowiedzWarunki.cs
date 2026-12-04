using System.Text.Json.Serialization;

namespace UKEN_HACKATHON.Models;

// odpowiedz open meteo warunki
public record OdpowiedzWarunki(
    [property: JsonPropertyName("current")] WarunkiTeraz? Teraz);

// warunki do obserwacji
public record WarunkiTeraz(
    [property: JsonPropertyName("time")] string? Czas,
    [property: JsonPropertyName("cloud_cover")] int? Zachmurzenie,
    [property: JsonPropertyName("visibility")] double? Widzialnosc,
    [property: JsonPropertyName("relative_humidity_2m")] int? Wilgotnosc,
    [property: JsonPropertyName("is_day")] int? Dzien
);
