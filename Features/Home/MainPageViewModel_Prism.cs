using CommunityToolkit.Mvvm.Input;
using DotNetTen.Features;
using DotNetTen.Features.Feature_One;

namespace DotNetTen;

public partial class MainPageViewModel_Prism : BasePageViewModel_Prism
{
    public MainPageViewModel_Prism(INavigationService navigationService) 
        : base(navigationService)
    {
    }

    public string Name { get; set; } = "Home";

    [RelayCommand]
    private Task RelativeNavigation()
    {
        return NavigationService.NavigateAsync(nameof(FeatureOnePage));
    }

    [RelayCommand]
    private Task AbsoluteNavigation()
    {
        return NavigationService.NavigateAsync($"/{nameof(NavigationPage)}/{nameof(FeatureOnePage)}");
    }
}