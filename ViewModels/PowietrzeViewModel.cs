using System.Globalization;
using System.Text.Json;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using UKEN_HACKATHON.Services;

namespace UKEN_HACKATHON.ViewModels;

public partial class PowietrzeViewModel : ObservableObject
{
    private readonly PowietrzeSerwis _serwis;
    private string _ostatniKlucz = "";

    public PowietrzeViewModel(PowietrzeSerwis serwis, LokalizacjaSerwis lokalizacja)
    {
        _serwis = serwis;
        Lokalizacja = lokalizacja;
    }

    public LokalizacjaSerwis Lokalizacja { get; }

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(OdswiezCommand))]
    private bool _isBusy;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(MaBlad))]
    private string _blad = "";

    // wartosci z api
    [ObservableProperty] private double? _pm10;
    [ObservableProperty] private double? _pm25;
    [ObservableProperty] private int? _indeks;
    [ObservableProperty] private double? _uv;
    [ObservableProperty] private string _ocena = "Brak";
    [ObservableProperty] private string _godzina = "Brak";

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

        _ostatniKlucz = Lokalizacja.Klucz;
        Blad = "";
        IsBusy = true;
        try
        {
            var dane = await _serwis.PobierzAsync(Lokalizacja.Szerokosc, Lokalizacja.Dlugosc);
            Pm10 = dane?.Teraz?.Pm10;
            Pm25 = dane?.Teraz?.Pm25;
            Indeks = dane?.Teraz?.Indeks;
            Uv = dane?.Teraz?.Uv;
            Ocena = Opis(Indeks);
            Godzina = Godz(dane?.Teraz?.Czas);
        }
        catch (HttpRequestException)
        {
            Blad = "Serwer nie odpowiada. Sprobuj za chwile.";
        }
        catch (TaskCanceledException)
        {
            Blad = "Serwer odpowiada za dlugo. Sprobuj ponownie.";
        }
        catch (JsonException)
        {
            Blad = "Serwer zwrocil dziwne dane. Sprobuj pozniej.";
        }
        catch (Exception ex)
        {
            Blad = "Nie udalo sie pobrac danych: " + ex.Message;
        }
        finally
        {
            IsBusy = false; // zawsze, nawet po bledzie
        }
    }

    private bool MoznaPobrac() => !IsBusy;

    // opis indeksu europejskiego
    private static string Opis(int? indeks) => indeks switch
    {
        null => "Brak",
        <= 20 => "Bardzo dobra",
        <= 40 => "Dobra",
        <= 60 => "Umiarkowana",
        <= 80 => "Zla",
        <= 100 => "Bardzo zla",
        _ => "Fatalna"
    };

    private static string Godz(string? czas) =>
        DateTime.TryParse(czas, CultureInfo.InvariantCulture, DateTimeStyles.None, out var data)
            ? data.ToString("HH:mm", CultureInfo.InvariantCulture)
            : "Brak";
}
