namespace DotNetTen;

public partial class App
{
    public App()
    {
        InitializeComponent();
    }

    protected override Window CreateWindow(IActivationState? activationState)
    {
        MainPage = new NavigationPage(
            new MainPage(IPlatformApplication.Current.Services.GetService<MainPageViewModel_Maui>()));
        return base.CreateWindow(activationState);
    }
}