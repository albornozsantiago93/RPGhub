namespace RPGHub.Maui.Services;

public sealed class LobbyNavigation : ILobbyNavigation
{
    private readonly IServiceProvider _services;

    public LobbyNavigation(IServiceProvider services)
    {
        _services = services;
    }

    public async Task OpenLobbyAsync(bool isDemo = false)
    {
        var navigation = Application.Current!.Windows[0].Page!.Navigation;
        var page = _services.GetRequiredService<LobbyPage>();
        await navigation.PushAsync(page);
        await page.InitializeAsync(isDemo);
    }

    public Task ReturnToLoginAsync()
    {
        return Application.Current!.Windows[0].Page!.Navigation.PopToRootAsync();
    }
}
