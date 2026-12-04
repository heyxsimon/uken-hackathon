using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Globalization;
using System.Runtime.CompilerServices;
using UKEN_HACKATHON.Models;
using UKEN_HACKATHON.Services;

namespace UKEN_HACKATHON.ViewModels;

public class DaneViewModel : INotifyPropertyChanged
{
    private readonly OpenMeteoService _pogoda;
    private readonly VisiblePlanetsService _planety;

    private string _szerokosc = "50.0647";
    private string _dlugosc = "19.9450";
    private string _blad = "";
    private bool _isBusy;

    public DaneViewModel(OpenMeteoService pogoda, VisiblePlanetsService planety)
    {
        _pogoda = pogoda;
        _planety = planety;
        PobierzCommand = new Command(async () => await Pobierz(), () => !IsBusy);
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    public ObservableCollection<Pomiar> Pomiary { get; } = new();
    public ObservableCollection<Obiekt> Obiekty { get; } = new();
    public Command PobierzCommand { get; }

    public string Szerokosc
    {
        get => _szerokosc;
        set => Ustaw(ref _szerokosc, value);
    }

    public string Dlugosc
    {
        get => _dlugosc;
        set => Ustaw(ref _dlugosc, value);
    }

    public bool IsBusy
    {
        get => _isBusy;
        set
        {
            if (!Ustaw(ref _isBusy, value)) return;
            Zmien(nameof(Wolne));
            PobierzCommand.ChangeCanExecute();
        }
    }

    public bool Wolne => !IsBusy;

    public string Blad
    {
        get => _blad;
        set
        {
            if (Ustaw(ref _blad, value)) Zmien(nameof(MaBlad));
        }
    }

    public bool MaBlad => !string.IsNullOrEmpty(Blad);

    public async Task Pobierz()
    {
        if (IsBusy) return;

        if (!Liczba(Szerokosc, out var szer) || !Liczba(Dlugosc, out var dl)
            || szer is < -90 or > 90 || dl is < -180 or > 180)
        {
            Blad = "podaj poprawne wspolrzedne: szerokosc od -90 do 90, dlugosc od -180 do 180";
            return;
        }

        Blad = "";
        IsBusy = true;

        try
        {
            var zadaniePogody = _pogoda.GetCurrentAsync(szer, dl);
            var zadaniePlanet = _planety.GetAsync(szer, dl);
            await Task.WhenAll(zadaniePogody, zadaniePlanet);

            Pokaz(await zadaniePogody);
            PokazObiekty(await zadaniePlanet);
        }
        catch (Exception ex)
        {
            Czysc();
            Blad = "nie udalo sie pobrac danych: " + ex.Message;
        }
        finally
        {
            IsBusy = false;
        }
    }

    // biezace wartosci pogody
    private void Pokaz(PogodaTeraz? teraz)
    {
        Pomiary.Clear();
        if (teraz is null)
        {
            Pomiary.Add(new Pomiar("pogoda", "brak danych"));
            return;
        }

        Pomiary.Add(new Pomiar("temperatura", Tekst(teraz.Temperatura, "F1", " C")));
        Pomiary.Add(new Pomiar("zachmurzenie", Tekst(teraz.Zachmurzenie, "F0", " %")));
        Pomiary.Add(new Pomiar("wiatr", Tekst(teraz.Wiatr, "F0", " km/h")));
        Pomiary.Add(new Pomiar("pora", teraz.Dzien switch { 1 => "dzien", 0 => "noc", _ => "brak" }));
        Pomiary.Add(new Pomiar("godzina pomiaru", Godzina(teraz.Czas)));
    }

    // obiekty nad horyzontem
    private void PokazObiekty(OdpowiedzPlanety? odpowiedz)
    {
        Obiekty.Clear();
        var widoczne = odpowiedz?.Dane
            .Where(o => o.NadHoryzontem)
            .OrderBy(o => o.Jasnosc)
            .ToList();

        if (widoczne is null) return;
        foreach (var obiekt in widoczne) Obiekty.Add(obiekt);
    }

    private void Czysc()
    {
        Pomiary.Clear();
        Obiekty.Clear();
    }

    // liczba lub brak
    private static string Tekst(double? wartosc, string format, string jednostka) =>
        wartosc is null ? "brak" : wartosc.Value.ToString(format, Kultura) + jednostka;

    private static string Godzina(string? czas) =>
        DateTime.TryParse(czas, Kultura, DateTimeStyles.None, out var data)
            ? data.ToString("HH:mm", Kultura)
            : "brak";

    private static bool Liczba(string? tekst, out double wartosc) =>
        double.TryParse(tekst?.Replace(',', '.'), NumberStyles.Float, Kultura, out wartosc);

    private static CultureInfo Kultura => CultureInfo.InvariantCulture;

    private bool Ustaw<T>(ref T pole, T wartosc, [CallerMemberName] string? nazwa = null)
    {
        if (EqualityComparer<T>.Default.Equals(pole, wartosc)) return false;
        pole = wartosc;
        Zmien(nazwa);
        return true;
    }

    private void Zmien(string? nazwa) =>
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nazwa));
}
