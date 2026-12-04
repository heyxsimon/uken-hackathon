using System.Text.Json.Serialization;

namespace UKEN_HACKATHON.Models;

// odpowiedz sunrise sunset
public record OdpowiedzZmierzch(
    [property: JsonPropertyName("results")] Zmierzch? Wyniki);

// pory dnia i nocy
public record Zmierzch(
    [property: JsonPropertyName("sunrise")] string? Wschod,
    [property: JsonPropertyName("sunset")] string? Zachod,
    [property: JsonPropertyName("astronomical_twilight_begin")] string? NocKoniec,
    [property: JsonPropertyName("astronomical_twilight_end")] string? NocStart
);
