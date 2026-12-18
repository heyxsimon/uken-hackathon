namespace UKEN_HACKATHON;

public partial class AppShell : Shell
{
    public AppShell()
    {
        InitializeComponent();
        Routing.RegisterRoute(nameof(MapaPage), typeof(MapaPage)); // wybor na mapie
    }
}