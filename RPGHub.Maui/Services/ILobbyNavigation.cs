namespace RPGHub.Maui.Services;

public interface ILobbyNavigation
{
    Task OpenLobbyAsync();
    Task ReturnToLoginAsync();
}
