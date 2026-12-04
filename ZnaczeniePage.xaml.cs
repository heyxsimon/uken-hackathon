using UKEN_HACKATHON.ViewModels;

namespace UKEN_HACKATHON;

public partial class ZnaczeniePage : ContentPage
{
    private readonly ZnaczenieViewModel _znaczenie;
    private bool _pierwszeWejscie = true;

    public ZnaczeniePage(ZnaczenieViewModel znaczenie)
    {
        InitializeComponent();
        _znaczenie = znaczenie;
        BindingContext = znaczenie;
    }

    // pobierz raz po wejsciu
    protected override async void OnAppearing()
    {
        base.OnAppearing();
        if (!_pierwszeWejscie) return;
        _pierwszeWejscie = false;
        await _znaczenie.OdswiezCommand.ExecuteAsync(null);
    }
}
