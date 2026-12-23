using RPGHub.Maui.Resources.Styles;

namespace RPGHub.Maui;

public sealed class App : Application
{
    private readonly IServiceProvider _services;

    public App(IServiceProvider services)
    {
        _services = services;
        Resources = new Styles();
    }

    protected override Window CreateWindow(IActivationState? activationState)
    {
        return new Window(new NavigationPage(_services.GetRequiredService<MainPage>()));
    }
}
