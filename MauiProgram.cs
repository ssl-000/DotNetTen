using DotNetTen.Features.Feature_One;

namespace DotNetTen;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder
            .UseMauiApp<App>()
            .SetupWithMaui()

            .ConfigureFonts(fonts =>
            {
                fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
            });

        return builder.Build();
    }

    /// <summary>
    /// Registers pages for navigation using Prism
    /// - Update App.xaml.cs to use not implement <c>CreateWindow</c>
    /// - Update FeatureOnePage.xaml.cs to use the default constructor
    /// - Update MainPage.xaml.cs to use the default constructor
    /// </summary>
    private static MauiAppBuilder SetupWithMaui(this MauiAppBuilder builder)
    {
        builder.Services.AddTransient<MainPage>();
        builder.Services.AddTransient<MainPageViewModel_Maui>();
        builder.Services.AddTransient<FeatureOnePage>();
        builder.Services.AddTransient<FeatureOnePageViewModel_Maui>();

        return builder;
    }
}