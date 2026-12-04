using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Globalization;
using System.Runtime.CompilerServices;
using UKEN_HACKATHON.Models;
using UKEN_HACKATHON.Services;

namespace UKEN_HACKATHON.ViewModels;

public class PowietrzeViewModel : INotifyPropertyChanged
{
    private readonly PowietrzeSerwis _serwis;

    private string _blad = "";
    private bool _isBusy;

    public PowietrzeViewModel(PowietrzeSerwis serwis)
    {
        _serwis = serwis;
        PobierzCommand = new Command(async () => await Pobierz(), () => !IsBusy);
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    public ObservableCollection<Pomiar> Pomiary { get; } = new();
    public Command PobierzCommand { get; }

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

        Blad = "";
        IsBusy = true;

        try
        {
            var odpowiedz = await _serwis.PobierzAsync();
            Pokaz(odpowiedz?.Teraz);
        }
        catch (Exception ex)
        {
            Pomiary.Clear();
            Blad = "nie udalo sie pobrac danych: " + ex.Message;
        }
        finally
        {
            IsBusy = false;
        }
    }

    // biezace wartosci powietrza
    private void Pokaz(PowietrzeTeraz? teraz)
    {
        Pomiary.Clear();
        if (teraz is null)
        {
            Pomiary.Add(new Pomiar("powietrze", "brak danych"));
            return;
        }

        Pomiary.Add(new Pomiar("pm10", Tekst(teraz.Pm10, "F1", " ug/m3")));
        Pomiary.Add(new Pomiar("pm2.5", Tekst(teraz.Pm25, "F1", " ug/m3")));
        Pomiary.Add(new Pomiar("indeks europejski", Tekst(teraz.Indeks, "F0", "")));
        Pomiary.Add(new Pomiar("ocena", Ocena(teraz.Indeks)));
        Pomiary.Add(new Pomiar("indeks uv", Tekst(teraz.Uv, "F1", "")));
        Pomiary.Add(new Pomiar("godzina pomiaru", Godzina(teraz.Czas)));
    }

    // opis indeksu europejskiego
    private static string Ocena(int? indeks) => indeks switch
    {
        null => "brak",
        <= 20 => "bardzo dobra",
        <= 40 => "dobra",
        <= 60 => "umiarkowana",
        <= 80 => "zla",
        <= 100 => "bardzo zla",
        _ => "fatalna"
    };

    private static string Tekst(double? wartosc, string format, string jednostka) =>
        wartosc is null ? "brak" : wartosc.Value.ToString(format, Kultura) + jednostka;

    private static string Godzina(string? czas) =>
        DateTime.TryParse(czas, Kultura, DateTimeStyles.None, out var data)
            ? data.ToString("HH:mm", Kultura)
            : "brak";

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
