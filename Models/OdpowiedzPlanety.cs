using System.Text.Json.Serialization;

namespace UKEN_HACKATHON.Models;

// odpowiedz visible planets
public record OdpowiedzPlanety(
    [property: JsonPropertyName("data")] List<Obiekt> Dane);

// jeden obiekt nieba
public record Obiekt(
    [property: JsonPropertyName("name")] string Nazwa,
    [property: JsonPropertyName("constellation")] string? Gwiazdozbior,
    [property: JsonPropertyName("altitude")] double Wysokosc,
    [property: JsonPropertyName("azimuth")] double Azymut,
    [property: JsonPropertyName("aboveHorizon")] bool NadHoryzontem,
    [property: JsonPropertyName("magnitude")] double Jasnosc
);
