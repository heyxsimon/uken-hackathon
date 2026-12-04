using System.Globalization;
using System.Text.Json;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using UKEN_HACKATHON.Services;

namespace UKEN_HACKATHON.ViewModels;

public partial class PowietrzeViewModel : ObservableObject
{
    private readonly PowietrzeSerwis _serwis;

    public PowietrzeViewModel(PowietrzeSerwis serwis) => _serwis = serwis;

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
    [ObservableProperty] private string _ocena = "brak";
    [ObservableProperty] private string _godzina = "brak";

    public bool MaBlad => !string.IsNullOrEmpty(Blad);

    [RelayCommand(CanExecute = nameof(MoznaPobrac))]
    private async Task Odswiez()
    {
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
            var dane = await _serwis.PobierzAsync();
            Pm10 = dane?.Teraz?.Pm10;
            Pm25 = dane?.Teraz?.Pm25;
            Indeks = dane?.Teraz?.Indeks;
            Uv = dane?.Teraz?.Uv;
            Ocena = Opis(Indeks);
            Godzina = Godz(dane?.Teraz?.Czas);
        }
        catch (HttpRequestException)
        {
            Blad = "serwer nie odpowiada, sprobuj za chwile";
        }
        catch (TaskCanceledException)
        {
            Blad = "serwer odpowiada za dlugo, sprobuj ponownie";
        }
        catch (JsonException)
        {
            Blad = "serwer zwrocil dziwne dane, sprobuj pozniej";
        }
        catch (Exception ex)
        {
            Blad = "nie udalo sie pobrac danych: " + ex.Message;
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
        null => "brak",
        <= 20 => "bardzo dobra",
        <= 40 => "dobra",
        <= 60 => "umiarkowana",
        <= 80 => "zla",
        <= 100 => "bardzo zla",
        _ => "fatalna"
    };

    private static string Godz(string? czas) =>
        DateTime.TryParse(czas, CultureInfo.InvariantCulture, DateTimeStyles.None, out var data)
            ? data.ToString("HH:mm", CultureInfo.InvariantCulture)
            : "brak";
}
