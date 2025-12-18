namespace DotNetTen.Features.Feature_One;

public partial class FeatureOnePage : ContentPage
{
    public FeatureOnePage(FeatureOnePageViewModel_Maui viewModel)
    {
        InitializeComponent();
        viewModel.NavigationService = Navigation;
        BindingContext = viewModel;
    }
}