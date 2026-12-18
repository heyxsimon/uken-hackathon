using System.Globalization;
using UKEN_HACKATHON.Services;

namespace UKEN_HACKATHON;

public partial class MapaPage : ContentPage
{
    private readonly LokalizacjaSerwis _lokalizacja;
    private double? _szerokosc;
    private double? _dlugosc;

    public MapaPage(LokalizacjaSerwis lokalizacja)
    {
        InitializeComponent();
        _lokalizacja = lokalizacja;
        WybranyLabel.Text = "Teraz: " + lokalizacja.Opis;
    }

    private static CultureInfo Kultura => CultureInfo.InvariantCulture;

    // wiadomosc z mapy
    private async void OnWiadomosc(object? sender, HybridWebViewRawMessageReceivedEventArgs e)
    {
        var czesci = e.Message?.Split(';') ?? [];

        if (czesci is ["gotowe"])
        {
            var skrypt = string.Create(Kultura, $"ustaw({_lokalizacja.Szerokosc}, {_lokalizacja.Dlugosc})");
            await MainThread.InvokeOnMainThreadAsync(() => Mapa.EvaluateJavaScriptAsync(skrypt));
            return;
        }

        if (czesci is ["punkt", var szer, var dl]
            && double.TryParse(szer, NumberStyles.Float, Kultura, out var s)
            && double.TryParse(dl, NumberStyles.Float, Kultura, out var d))
        {
            _szerokosc = s;
            _dlugosc = d;
            MainThread.BeginInvokeOnMainThread(() =>
            {
                WybranyLabel.Text = string.Create(Kultura, $"Wybrane: {s:F4}, {d:F4}");
                ZapiszBtn.IsEnabled = true;
            });
        }
    }

    // zapis i powrot
    private async void OnZapisz(object? sender, EventArgs e)
    {
        if (_szerokosc is null || _dlugosc is null) return;
        _lokalizacja.Ustaw(_szerokosc.Value, _dlugosc.Value, "Wybrane miejsce");
        await Shell.Current.GoToAsync("..");
    }

    private async void OnAnuluj(object? sender, EventArgs e) => await Shell.Current.GoToAsync("..");
}
