using System.Collections.ObjectModel;
using System.Globalization;
using System.Text.Json;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using UKEN_HACKATHON.Models;
using UKEN_HACKATHON.Services;

namespace UKEN_HACKATHON.ViewModels;

public partial class ZnaczenieViewModel : ObservableObject
{
    private readonly WarunkiSerwis _warunki;
    private readonly ZmierzchSerwis _zmierzch;
    private readonly VisiblePlanetsService _planety;

    private string _ostatniKlucz = "";

    public ZnaczenieViewModel(WarunkiSerwis warunki, ZmierzchSerwis zmierzch, VisiblePlanetsService planety,
        LokalizacjaSerwis lokalizacja)
    {
        Lokalizacja = lokalizacja;
        _warunki = warunki;
        _zmierzch = zmierzch;
        _planety = planety;
    }

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(OdswiezCommand))]
    private bool _isBusy;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(MaBlad))]
    private string _blad = "";

    [ObservableProperty] private string _werdykt = "Nacisnij przycisk, zeby sprawdzic niebo.";

    public LokalizacjaSerwis Lokalizacja { get; }

    public ObservableCollection<Wskazowka> Wskazowki { get; } = new();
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
            var oWarunkach = _warunki.PobierzAsync(szer, dl);
            var oZmierzchu = _zmierzch.PobierzAsync(szer, dl);
            var oNiebie = _planety.GetAsync(szer, dl);
            await Task.WhenAll(oWarunkach, oZmierzchu, oNiebie);

            Oceny((await oWarunkach)?.Teraz, (await oZmierzchu)?.Wyniki, await oNiebie);
        }
        catch (HttpRequestException)
        {
            Wskazowki.Clear();
            Werdykt = "Brak oceny.";
            Blad = "Serwer nie odpowiada. Sprobuj za chwile.";
        }
        catch (TaskCanceledException)
        {
            Wskazowki.Clear();
            Werdykt = "Brak oceny.";
            Blad = "Serwer odpowiada za dlugo. Sprobuj ponownie.";
        }
        catch (JsonException)
        {
            Wskazowki.Clear();
            Werdykt = "Brak oceny.";
            Blad = "Serwer zwrocil dziwne dane. Sprobuj pozniej.";
        }
        catch (Exception ex)
        {
            Wskazowki.Clear();
            Werdykt = "Brak oceny.";
            Blad = "Nie udalo sie pobrac danych: " + ex.Message;
        }
        finally
        {
            IsBusy = false; // zawsze, nawet po bledzie
        }
    }

    private bool MoznaPobrac() => !IsBusy;

    // progi i rady
    private void Oceny(WarunkiTeraz? teraz, Zmierzch? pory, OdpowiedzPlanety? niebo)
    {
        Wskazowki.Clear();
        Chmury(teraz?.Zachmurzenie);
        Powietrze(teraz?.Widzialnosc);
        Para(teraz?.Wilgotnosc);
        Ciemnosc(pory, teraz?.Dzien);
        Obiekt(niebo);
        Werdykt = Podsumuj();
    }

    private void Chmury(int? zachmurzenie)
    {
        if (zachmurzenie is null)
        {
            Wskazowki.Add(new Wskazowka("Zachmurzenie", "Brak", "do 30 %", false, "Brak danych o chmurach."));
            return;
        }

        var rada = zachmurzenie switch
        {
            <= 30 => "Niebo czyste, warto wyjsc.",
            <= 70 => "Chmury miejscami, moze sie udac.",
            _ => "Niebo zakryte, dzis nic nie zobaczysz."
        };
        Wskazowki.Add(new Wskazowka("Zachmurzenie", zachmurzenie + " %", "do 30 %", zachmurzenie <= 30, rada));
    }

    private void Powietrze(double? metry)
    {
        if (metry is null)
        {
            Wskazowki.Add(new Wskazowka("Widzialnosc", "Brak", "od 10 km", false, "Brak danych o widzialnosci."));
            return;
        }

        var km = metry.Value / 1000;
        var dobrze = km >= 10;
        var rada = dobrze
            ? "Powietrze przejrzyste, obraz bedzie ostry."
            : "Mgla albo smog, gwiazdy beda blade.";
        Wskazowki.Add(new Wskazowka("Widzialnosc", km.ToString("F0", Kultura) + " km", "od 10 km", dobrze, rada));
    }

    private void Para(int? wilgotnosc)
    {
        if (wilgotnosc is null)
        {
            Wskazowki.Add(new Wskazowka("Wilgotnosc", "Brak", "do 90 %", false, "Brak danych o wilgotnosci."));
            return;
        }

        var dobrze = wilgotnosc <= 90;
        var rada = dobrze
            ? "Szkla nie powinny parowac."
            : "Optyka bedzie parowac, we scierke.";
        Wskazowki.Add(new Wskazowka("Wilgotnosc", wilgotnosc + " %", "do 90 %", dobrze, rada));
    }

    // ciemno po zmierzchu astronomicznym
    private void Ciemnosc(Zmierzch? pory, int? dzien)
    {
        var teraz = DateTimeOffset.Now;
        var start = Czas(pory?.NocStart);
        var koniec = Czas(pory?.NocKoniec);

        if (start is null || koniec is null)
        {
            var jasno = dzien == 1;
            Wskazowki.Add(new Wskazowka("Pora doby", jasno ? "Dzien" : "Noc", "po zmierzchu", !jasno,
                jasno ? "Poczekaj do wieczora." : "Jest ciemno, mozna patrzec."));
            return;
        }

        var ciemno = teraz >= start.Value || teraz <= koniec.Value;
        var godzina = start.Value.ToLocalTime().ToString("HH:mm", Kultura);
        var rada = ciemno
            ? "Jest wystarczajaco ciemno."
            : "Poczekaj do " + godzina + ", wczesniej niebo jest za jasne.";
        Wskazowki.Add(new Wskazowka("Pora doby", teraz.ToLocalTime().ToString("HH:mm", Kultura),
            "po " + godzina, ciemno, rada));
    }

    // najlepszy obiekt nad horyzontem
    private void Obiekt(OdpowiedzPlanety? niebo)
    {
        var najlepszy = niebo?.Dane
            .Where(o => o.NadHoryzontem && o.Nazwa != "Sun" && o.Jasnosc <= 6)
            .OrderByDescending(o => o.Wysokosc)
            .FirstOrDefault();

        if (najlepszy is null)
        {
            Wskazowki.Add(new Wskazowka("Obiekt do obserwacji", "Brak", "wysokosc od 15 st.", false,
                "Nic jasnego nie wzeszlo, sprobuj o innej porze."));
            return;
        }

        var dobrze = najlepszy.Wysokosc >= 15;
        var wysokosc = najlepszy.Wysokosc.ToString("F0", Kultura);
        var rada = dobrze
            ? "Szukaj na " + Kierunek(najlepszy.Azymut) + ", " + wysokosc + " st. nad horyzontem."
            : "Jest nisko nad horyzontem, zaslonia go budynki i drzewa.";
        Wskazowki.Add(new Wskazowka("Obiekt do obserwacji", najlepszy.Nazwa + ", " + wysokosc + " st.",
            "wysokosc od 15 st.", dobrze, rada));
    }

    private string Podsumuj()
    {
        var slabe = Wskazowki.Count(w => !w.Dobrze);
        return slabe switch
        {
            0 => "Dzis warto wyjsc i popatrzec w niebo.",
            1 => "Mozna sprobowac, jeden warunek jest slaby.",
            2 => "Warunki srednie, raczej sie nie uda.",
            _ => "Dzis nie warto, zostan w domu."
        };
    }

    // azymut na strone swiata
    private static string Kierunek(double azymut) => (azymut % 360) switch
    {
        < 22.5 => "polnocy",
        < 67.5 => "polnocnym wschodzie",
        < 112.5 => "wschodzie",
        < 157.5 => "poludniowym wschodzie",
        < 202.5 => "poludniu",
        < 247.5 => "poludniowym zachodzie",
        < 292.5 => "zachodzie",
        < 337.5 => "polnocnym zachodzie",
        _ => "polnocy"
    };

    private static DateTimeOffset? Czas(string? tekst) =>
        DateTimeOffset.TryParse(tekst, Kultura, DateTimeStyles.None, out var czas) ? czas : null;

    private static CultureInfo Kultura => CultureInfo.InvariantCulture;
}
