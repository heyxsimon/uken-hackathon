using System.Text.Json.Serialization;

namespace UKEN_HACKATHON.Models;

public class VisiblePlanetsResponse
{
    [JsonPropertyName("meta")] public VisiblePlanetsMeta? Meta { get; set; }
    [JsonPropertyName("data")] public List<CelestialBody> Data { get; set; } = new();
}

public class VisiblePlanetsMeta
{
    [JsonPropertyName("time")] public string? Time { get; set; }
    [JsonPropertyName("latitude")] public double Latitude { get; set; }
    [JsonPropertyName("longitude")] public double Longitude { get; set; }
}

public class CelestialBody
{
    [JsonPropertyName("name")] public string Name { get; set; } = "";
    [JsonPropertyName("constellation")] public string? Constellation { get; set; }
    [JsonPropertyName("altitude")] public double Altitude { get; set; }
    [JsonPropertyName("azimuth")] public double Azimuth { get; set; }
    [JsonPropertyName("aboveHorizon")] public bool AboveHorizon { get; set; }
    [JsonPropertyName("magnitude")] public double Magnitude { get; set; }
    [JsonPropertyName("nakedEyeObject")] public bool NakedEyeObject { get; set; }

    public string Summary =>
        $"{Name} - {Constellation}, wys. {Altitude:F1} st., azymut {Azimuth:F0} st., jasnosc {Magnitude:F1}";
}

public class OpenMeteoResponse
{
    [JsonPropertyName("current")] public CurrentWeather? Current { get; set; }
}

public class CurrentWeather
{
    [JsonPropertyName("time")] public string? Time { get; set; }
    [JsonPropertyName("temperature_2m")] public double Temperature { get; set; }
    [JsonPropertyName("cloud_cover")] public int CloudCover { get; set; }
    [JsonPropertyName("is_day")] public int IsDay { get; set; }
    [JsonPropertyName("weather_code")] public int WeatherCode { get; set; }
    [JsonPropertyName("wind_speed_10m")] public double WindSpeed { get; set; }
}
