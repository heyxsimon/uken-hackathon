using Microsoft.Extensions.DependencyInjection;

namespace UKEN_HACKATHON;

public partial class App : Application
{
    public App()
    {
        InitializeComponent();
        UserAppTheme = AppTheme.Dark; // zawsze ciemny
    }

    protected override Window CreateWindow(IActivationState? activationState)
    {
        return new Window(new AppShell());
    }
}