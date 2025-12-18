using CommunityToolkit.Mvvm.Input;
using DotNetTen.Features;
using DotNetTen.Features.Feature_One;

namespace DotNetTen;

public partial class MainPageViewModel_Maui : BasePageViewModel_Maui
{
    public string Name { get; set; } = "Home";

    [RelayCommand]
    private Task RelativeNavigation()
    {
        return NavigationService.PushAsync(IPlatformApplication.Current.Services.GetService<FeatureOnePage>());
    }

    [RelayCommand]
    private Task AbsoluteNavigation()
    {
        Application.Current.MainPage =
            new NavigationPage(IPlatformApplication.Current.Services.GetService<FeatureOnePage>());
        return Task.CompletedTask;
    }
}