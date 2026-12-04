using System.Globalization;
using UKEN_HACKATHON.Services;

namespace UKEN_HACKATHON;

public partial class MainPage : ContentPage
{
    private readonly VisiblePlanetsService _planets;
    private readonly OpenMeteoService _weather;

    public MainPage(VisiblePlanetsService planets, OpenMeteoService weather)
    {
        InitializeComponent();
        _planets = planets;
        _weather = weather;
    }

    private async void OnLoadClicked(object? sender, EventArgs e)
    {
        if (!TryParse(LatEntry.Text, out var lat) || !TryParse(LonEntry.Text, out var lon)
            || lat is < -90 or > 90 || lon is < -180 or > 180)
        {
            ShowError("Podaj poprawne współrzędne (szer. -90..90, dł. -180..180).");
            return;
        }

        ErrorLabel.IsVisible = false;
        Spinner.IsVisible = Spinner.IsRunning = true;
        LoadBtn.IsEnabled = false;

        try
        {
            var weatherTask = _weather.GetCurrentAsync(lat, lon);
            var planetsTask = _planets.GetAsync(lat, lon);
            await Task.WhenAll(weatherTask, planetsTask);

            var w = weatherTask.Result;
            WeatherLabel.Text = w is null
                ? "Brak danych"
                : $"{w.Temperature:F1} °C, zachmurzenie {w.CloudCover}%, wiatr {w.WindSpeed:F0} km/h, " +
                  (w.IsDay == 1 ? "dzień" : "noc");

            var visible = planetsTask.Result?.Data
                .Where(b => b.AboveHorizon)
                .OrderBy(b => b.Magnitude)
                .Select(b => b.Summary)
                .ToList();
            PlanetsLabel.Text = visible is { Count: > 0 }
                ? string.Join(Environment.NewLine, visible)
                : "Żaden obiekt nie jest teraz nad horyzontem.";
        }
        catch (Exception ex)
        {
            ShowError($"Błąd pobierania danych: {ex.Message}");
        }
        finally
        {
            Spinner.IsVisible = Spinner.IsRunning = false;
            LoadBtn.IsEnabled = true;
        }
    }

    private static bool TryParse(string? text, out double value) =>
        double.TryParse(text?.Replace(',', '.'), NumberStyles.Float, CultureInfo.InvariantCulture, out value);

    private void ShowError(string message)
    {
        ErrorLabel.Text = message;
        ErrorLabel.IsVisible = true;
    }
}
