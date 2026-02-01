using Microsoft.Extensions.Logging;
using NewsReaderApp.Services;
using NewsReaderApp.ViewModels;
using NewsReaderApp.Views;

namespace NewsReaderApp;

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

        // Services
        builder.Services.AddSingleton<GuardianApiService>();

        // ViewModels
        builder.Services.AddTransient<NewsListViewModel>();
        builder.Services.AddTransient<NewsDetailViewModel>();

        // Views
        builder.Services.AddTransient<NewsListPage>();
        builder.Services.AddTransient<NewsDetailPage>();

#if DEBUG
        builder.Logging.AddDebug();
#endif

        return builder.Build();
    }
}
