using CommunityToolkit.Mvvm.Input;

namespace DotNetTen.Features.Feature_One;

public partial class FeatureOnePageViewModel_Maui : BasePageViewModel_Maui
{
    public string Name { get; set; } = "Feature One";
    
    [RelayCommand]
    private Task RelativeNavigation()
    {
        return NavigationService.PushAsync(IPlatformApplication.Current.Services.GetService<MainPage>());
    }

    [RelayCommand]
    private Task AbsoluteNavigation()
    {
        Application.Current.MainPage = new NavigationPage (IPlatformApplication.Current.Services.GetService<MainPage>());
        return Task.CompletedTask;
    }
}