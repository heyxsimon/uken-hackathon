using UKEN_HACKATHON.ViewModels;

namespace UKEN_HACKATHON;

public partial class PowietrzePage : ContentPage
{
    private readonly PowietrzeViewModel _powietrze;
    private bool _pierwszeWejscie = true;

    public PowietrzePage(PowietrzeViewModel powietrze)
    {
        InitializeComponent();
        _powietrze = powietrze;
        BindingContext = powietrze;
    }

    // pobierz raz po wejsciu
    protected override async void OnAppearing()
    {
        base.OnAppearing();
        if (!_pierwszeWejscie) return;
        _pierwszeWejscie = false;
        await _powietrze.OdswiezCommand.ExecuteAsync(null);
    }
}
