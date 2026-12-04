using System.Collections.ObjectModel;
using System.Globalization;
using System.Text.Json;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using UKEN_HACKATHON.Models;
using UKEN_HACKATHON.Services;

namespace UKEN_HACKATHON.ViewModels;

public partial class DaneViewModel : ObservableObject
{
    private readonly OpenMeteoService _pogoda;
    private readonly VisiblePlanetsService _planety;

    public DaneViewModel(OpenMeteoService pogoda, VisiblePlanetsService planety)
    {
        _pogoda = pogoda;
        _planety = planety;
    }

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(OdswiezCommand))]
    private bool _isBusy;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(MaBlad))]
    private string _blad = "";

    // wspolrzedne z formularza
    [ObservableProperty] private string _szerokosc = "50.0647";
    [ObservableProperty] private string _dlugosc = "19.9450";

    // wartosci pogody
    [ObservableProperty] private double? _temperatura;
    [ObservableProperty] private int? _zachmurzenie;
    [ObservableProperty] private double? _wiatr;
    [ObservableProperty] private string _pora = "brak";
    [ObservableProperty] private string _godzina = "brak";

    public ObservableCollection<Obiekt> Obiekty { get; } = new();

    public bool MaBlad => !string.IsNullOrEmpty(Blad);

    [RelayCommand(CanExecute = nameof(MoznaPobrac))]
    private async Task Odswiez()
    {
        if (!Liczba(Szerokosc, out var szer) || !Liczba(Dlugosc, out var dl)
            || szer is < -90 or > 90 || dl is < -180 or > 180)
        {
            Blad = "podaj poprawne wspolrzedne: szerokosc od -90 do 90, dlugosc od -180 do 180";
            return;
        }

        // najpierw sprawdz siec
        if (Connectivity.Current.NetworkAccess != NetworkAccess.Internet)
        {
            Blad = "brak internetu, wlacz wifi albo dane";
            return;
        }

        Blad = "";
        IsBusy = true;
        try
        {
            var zadaniePogody = _pogoda.GetCurrentAsync(szer, dl);
            var zadaniePlanet = _planety.GetAsync(szer, dl);
            await Task.WhenAll(zadaniePogody, zadaniePlanet);

            var teraz = await zadaniePogody;
            Temperatura = teraz?.Temperatura;
            Zachmurzenie = teraz?.Zachmurzenie;
            Wiatr = teraz?.Wiatr;
            Pora = teraz?.Dzien switch { 1 => "dzien", 0 => "noc", _ => "brak" };
            Godzina = Godz(teraz?.Czas);

            PokazObiekty(await zadaniePlanet);
        }
        catch (HttpRequestException)
        {
            Obiekty.Clear();
            Blad = "serwer nie odpowiada, sprobuj za chwile";
        }
        catch (TaskCanceledException)
        {
            Obiekty.Clear();
            Blad = "serwer odpowiada za dlugo, sprobuj ponownie";
        }
        catch (JsonException)
        {
            Obiekty.Clear();
            Blad = "serwer zwrocil dziwne dane, sprobuj pozniej";
        }
        catch (Exception ex)
        {
            Obiekty.Clear();
            Blad = "nie udalo sie pobrac danych: " + ex.Message;
        }
        finally
        {
            IsBusy = false; // zawsze, nawet po bledzie
        }
    }

    private bool MoznaPobrac() => !IsBusy;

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

    private static string Godz(string? czas) =>
        DateTime.TryParse(czas, Kultura, DateTimeStyles.None, out var data)
            ? data.ToString("HH:mm", Kultura)
            : "brak";

    private static bool Liczba(string? tekst, out double wartosc) =>
        double.TryParse(tekst?.Replace(',', '.'), NumberStyles.Float, Kultura, out wartosc);

    private static CultureInfo Kultura => CultureInfo.InvariantCulture;
}
