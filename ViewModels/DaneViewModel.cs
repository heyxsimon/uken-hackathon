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
    private string _ostatniKlucz = "";

    public DaneViewModel(OpenMeteoService pogoda, VisiblePlanetsService planety, LokalizacjaSerwis lokalizacja)
    {
        _pogoda = pogoda;
        _planety = planety;
        Lokalizacja = lokalizacja;
    }

    public LokalizacjaSerwis Lokalizacja { get; }

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(OdswiezCommand))]
    private bool _isBusy;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(MaBlad))]
    private string _blad = "";

    // wartosci pogody
    [ObservableProperty] private double? _temperatura;
    [ObservableProperty] private int? _zachmurzenie;
    [ObservableProperty] private double? _wiatr;
    [ObservableProperty] private string _pora = "Brak";
    [ObservableProperty] private string _godzina = "Brak";

    public ObservableCollection<Obiekt> Obiekty { get; } = new();

    public bool MaBlad => !string.IsNullOrEmpty(Blad);

    // pobierz gdy nowe miejsce
    public async Task Wejscie()
    {
        if (_ostatniKlucz == Lokalizacja.Klucz || !OdswiezCommand.CanExecute(null)) return;
        await OdswiezCommand.ExecuteAsync(null);
    }

    [RelayCommand]
    private static Task WybierzNaMapie() => Shell.Current.GoToAsync(nameof(MapaPage));

    [RelayCommand(CanExecute = nameof(MoznaPobrac))]
    private async Task Odswiez()
    {
        // najpierw sprawdz siec
        if (Connectivity.Current.NetworkAccess != NetworkAccess.Internet)
        {
            Blad = "Brak internetu. Wlacz Wi-Fi albo dane komorkowe.";
            return;
        }

        var szer = Lokalizacja.Szerokosc;
        var dl = Lokalizacja.Dlugosc;
        _ostatniKlucz = Lokalizacja.Klucz;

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
            Pora = teraz?.Dzien switch { 1 => "Dzien", 0 => "Noc", _ => "Brak" };
            Godzina = Godz(teraz?.Czas);

            PokazObiekty(await zadaniePlanet);
        }
        catch (HttpRequestException)
        {
            Obiekty.Clear();
            Blad = "Serwer nie odpowiada. Sprobuj za chwile.";
        }
        catch (TaskCanceledException)
        {
            Obiekty.Clear();
            Blad = "Serwer odpowiada za dlugo. Sprobuj ponownie.";
        }
        catch (JsonException)
        {
            Obiekty.Clear();
            Blad = "Serwer zwrocil dziwne dane. Sprobuj pozniej.";
        }
        catch (Exception ex)
        {
            Obiekty.Clear();
            Blad = "Nie udalo sie pobrac danych: " + ex.Message;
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
        DateTime.TryParse(czas, CultureInfo.InvariantCulture, DateTimeStyles.None, out var data)
            ? data.ToString("HH:mm", CultureInfo.InvariantCulture)
            : "Brak";
}
