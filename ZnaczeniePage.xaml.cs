using UKEN_HACKATHON.ViewModels;

namespace UKEN_HACKATHON;

public partial class ZnaczeniePage : ContentPage
{
    private readonly ZnaczenieViewModel _znaczenie;

    public ZnaczeniePage(ZnaczenieViewModel znaczenie)
    {
        InitializeComponent();
        _znaczenie = znaczenie;
        BindingContext = znaczenie;
    }

    // pobierz przy wejsciu
    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _znaczenie.Wejscie();
    }
}
