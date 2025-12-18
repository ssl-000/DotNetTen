using CommunityToolkit.Mvvm.ComponentModel;

namespace DotNetTen.Features;

public partial class BasePageViewModel_Maui : ObservableObject
{
    public INavigation NavigationService { get; set; }
}