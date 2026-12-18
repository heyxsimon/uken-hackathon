using UKEN_HACKATHON.ViewModels;

namespace UKEN_HACKATHON;

public partial class PowietrzePage : ContentPage
{
    private readonly PowietrzeViewModel _powietrze;

    public PowietrzePage(PowietrzeViewModel powietrze)
    {
        InitializeComponent();
        _powietrze = powietrze;
        BindingContext = powietrze;
    }

    // pobierz przy wejsciu
    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _powietrze.Wejscie();
    }
}
