using UKEN_HACKATHON.ViewModels;

namespace UKEN_HACKATHON;

public partial class MainPage : ContentPage
{
    private readonly DaneViewModel _dane;

    public MainPage(DaneViewModel dane)
    {
        InitializeComponent();
        _dane = dane;
        BindingContext = dane;
    }

    // pobierz przy wejsciu
    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _dane.Wejscie();
    }
}
