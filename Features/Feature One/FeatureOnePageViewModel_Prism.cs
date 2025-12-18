using CommunityToolkit.Mvvm.Input;

namespace DotNetTen.Features.Feature_One;

public partial class FeatureOnePageViewModel_Prism : BasePageViewModel_Prism
{
    public FeatureOnePageViewModel_Prism(INavigationService serviceProvider) 
        : base(serviceProvider)
    {
    }

    public string Name { get; set; } = "Feature One";
    
    [RelayCommand]
    private Task RelativeNavigation()
    {
        return NavigationService.NavigateAsync(nameof(MainPage));
    }

    [RelayCommand]
    private Task AbsoluteNavigation()
    {
        return NavigationService.NavigateAsync($"/{nameof(NavigationPage)}/{nameof(FeatureOnePage)}");
    }
}