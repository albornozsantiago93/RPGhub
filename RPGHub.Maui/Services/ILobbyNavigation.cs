namespace RPGHub.Maui.Services;

public interface ILobbyNavigation
{
    Task OpenLobbyAsync(bool isDemo = false);
    Task ReturnToLoginAsync();
}
