using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Globalization;
using System.Runtime.CompilerServices;
using UKEN_HACKATHON.Models;
using UKEN_HACKATHON.Services;

namespace UKEN_HACKATHON.ViewModels;

public class ZnaczenieViewModel : INotifyPropertyChanged
{
    private readonly WarunkiSerwis _warunki;
    private readonly ZmierzchSerwis _zmierzch;
    private readonly VisiblePlanetsService _planety;

    private string _blad = "";
    private string _werdykt = "nacisnij przycisk, zeby sprawdzic niebo";
    private bool _isBusy;

    public ZnaczenieViewModel(WarunkiSerwis warunki, ZmierzchSerwis zmierzch, VisiblePlanetsService planety)
    {
        _warunki = warunki;
        _zmierzch = zmierzch;
        _planety = planety;
        PobierzCommand = new Command(async () => await Pobierz(), () => !IsBusy);
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    public ObservableCollection<Wskazowka> Wskazowki { get; } = new();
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

    public string Werdykt
    {
        get => _werdykt;
        set => Ustaw(ref _werdykt, value);
    }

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
            var oWarunkach = _warunki.PobierzAsync();
            var oZmierzchu = _zmierzch.PobierzAsync();
            var oNiebie = _planety.GetAsync(50.06, 19.94);
            await Task.WhenAll(oWarunkach, oZmierzchu, oNiebie);

            Oceny((await oWarunkach)?.Teraz, (await oZmierzchu)?.Wyniki, await oNiebie);
        }
        catch (Exception ex)
        {
            Wskazowki.Clear();
            Werdykt = "brak oceny";
            Blad = "nie udalo sie pobrac danych: " + ex.Message;
        }
        finally
        {
            IsBusy = false;
        }
    }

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
            Wskazowki.Add(new Wskazowka("zachmurzenie", "brak", "do 30 %", false, "brak danych o chmurach"));
            return;
        }

        var rada = zachmurzenie switch
        {
            <= 30 => "niebo czyste, warto wyjsc",
            <= 70 => "chmury miejscami, moze sie udac",
            _ => "niebo zakryte, dzis nic nie zobaczysz"
        };
        Wskazowki.Add(new Wskazowka("zachmurzenie", zachmurzenie + " %", "do 30 %", zachmurzenie <= 30, rada));
    }

    private void Powietrze(double? metry)
    {
        if (metry is null)
        {
            Wskazowki.Add(new Wskazowka("widzialnosc", "brak", "od 10 km", false, "brak danych o widzialnosci"));
            return;
        }

        var km = metry.Value / 1000;
        var dobrze = km >= 10;
        var rada = dobrze
            ? "powietrze przejrzyste, obraz bedzie ostry"
            : "mgla albo smog, gwiazdy beda blade";
        Wskazowki.Add(new Wskazowka("widzialnosc", km.ToString("F0", Kultura) + " km", "od 10 km", dobrze, rada));
    }

    private void Para(int? wilgotnosc)
    {
        if (wilgotnosc is null)
        {
            Wskazowki.Add(new Wskazowka("wilgotnosc", "brak", "do 90 %", false, "brak danych o wilgotnosci"));
            return;
        }

        var dobrze = wilgotnosc <= 90;
        var rada = dobrze
            ? "szkla nie powinny parowac"
            : "optyka bedzie parowac, we scierke";
        Wskazowki.Add(new Wskazowka("wilgotnosc", wilgotnosc + " %", "do 90 %", dobrze, rada));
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
            Wskazowki.Add(new Wskazowka("pora doby", jasno ? "dzien" : "noc", "po zmierzchu", !jasno,
                jasno ? "poczekaj do wieczora" : "jest ciemno, mozna patrzec"));
            return;
        }

        var ciemno = teraz >= start.Value || teraz <= koniec.Value;
        var godzina = start.Value.ToLocalTime().ToString("HH:mm", Kultura);
        var rada = ciemno
            ? "jest wystarczajaco ciemno"
            : "poczekaj do " + godzina + ", wczesniej niebo jest za jasne";
        Wskazowki.Add(new Wskazowka("pora doby", teraz.ToLocalTime().ToString("HH:mm", Kultura),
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
            Wskazowki.Add(new Wskazowka("obiekt do obserwacji", "brak", "wysokosc od 15 st.", false,
                "nic jasnego nie wzeszlo, sprobuj o innej porze"));
            return;
        }

        var dobrze = najlepszy.Wysokosc >= 15;
        var wysokosc = najlepszy.Wysokosc.ToString("F0", Kultura);
        var rada = dobrze
            ? "szukaj na " + Kierunek(najlepszy.Azymut) + ", " + wysokosc + " st. nad horyzontem"
            : "jest nisko nad horyzontem, zaslonia go budynki i drzewa";
        Wskazowki.Add(new Wskazowka("obiekt do obserwacji", najlepszy.Nazwa + ", " + wysokosc + " st.",
            "wysokosc od 15 st.", dobrze, rada));
    }

    private string Podsumuj()
    {
        var slabe = Wskazowki.Count(w => !w.Dobrze);
        return slabe switch
        {
            0 => "dzis warto wyjsc i popatrzec w niebo",
            1 => "mozna sprobowac, jeden warunek jest slaby",
            2 => "warunki srednie, raczej sie nie uda",
            _ => "dzis nie warto, zostan w domu"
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
