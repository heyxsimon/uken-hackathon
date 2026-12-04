using UKEN_HACKATHON.ViewModels;

namespace UKEN_HACKATHON;

public partial class MainPage : ContentPage
{
    private readonly DaneViewModel _dane;
    private bool _pierwszeWejscie = true;

    public MainPage(DaneViewModel dane)
    {
        InitializeComponent();
        _dane = dane;
        BindingContext = dane;
    }

    // pobierz raz po wejsciu
    protected override async void OnAppearing()
    {
        base.OnAppearing();
        if (!_pierwszeWejscie) return;
        _pierwszeWejscie = false;
        await _dane.OdswiezCommand.ExecuteAsync(null);
    }
}
