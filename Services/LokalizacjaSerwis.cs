using System.Globalization;
using CommunityToolkit.Mvvm.ComponentModel;

namespace UKEN_HACKATHON.Services;

// wspolna lokalizacja aplikacji
public partial class LokalizacjaSerwis : ObservableObject
{
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Opis))]
    private double _szerokosc = 50.0647;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Opis))]
    private double _dlugosc = 19.9450;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Opis))]
    private string _nazwa = "Krakow";

    // tekst na ekran
    public string Opis => string.Create(CultureInfo.InvariantCulture,
        $"{Nazwa}, {Szerokosc:F4}, {Dlugosc:F4}");

    // klucz do porownania
    public string Klucz => string.Create(CultureInfo.InvariantCulture, $"{Szerokosc:F4};{Dlugosc:F4}");

    public void Ustaw(double szerokosc, double dlugosc, string nazwa)
    {
        Szerokosc = szerokosc;
        Dlugosc = dlugosc;
        Nazwa = nazwa;
    }
}
