using CommunityToolkit.Mvvm.ComponentModel;

namespace DotNetTen.Features;

public partial class BasePageViewModel_Prism : ObservableObject
{
    public BasePageViewModel_Prism(INavigationService serviceProvider)
    {
        NavigationService = serviceProvider;
    }
    
    public INavigationService NavigationService { get; private set; }
}