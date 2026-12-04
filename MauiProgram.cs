using Microsoft.Extensions.Logging;

using UKEN_HACKATHON.Services;
using UKEN_HACKATHON.ViewModels;

namespace UKEN_HACKATHON;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder
            .UseMauiApp<App>()
            .ConfigureFonts(fonts =>
            {
                fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
            });

        // wspolny klient, limit czasu
        builder.Services.AddSingleton(new HttpClient { Timeout = TimeSpan.FromSeconds(10) });
        builder.Services.AddSingleton<VisiblePlanetsService>();
        builder.Services.AddSingleton<OpenMeteoService>();
        builder.Services.AddSingleton<PowietrzeSerwis>();
        builder.Services.AddSingleton<WarunkiSerwis>();
        builder.Services.AddSingleton<ZmierzchSerwis>();
        builder.Services.AddTransient<DaneViewModel>();
        builder.Services.AddTransient<PowietrzeViewModel>();
        builder.Services.AddTransient<MainPage>();
        builder.Services.AddTransient<PowietrzePage>();
        builder.Services.AddTransient<ZnaczenieViewModel>();
        builder.Services.AddTransient<ZnaczeniePage>();

#if DEBUG
        builder.Logging.AddDebug();
#endif

        return builder.Build();
    }
}