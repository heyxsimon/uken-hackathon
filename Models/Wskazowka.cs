namespace UKEN_HACKATHON.Models;

// jedna rada z progiem
public record Wskazowka(string Nazwa, string Wartosc, string Prog, bool Dobrze, string Rada)
{
    public string Stan => Dobrze ? "ok" : "uwaga";
}
