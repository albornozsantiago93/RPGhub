namespace RPGHub.Client.Application.Interfaces;

public interface IAuthenticationGateway
{
    Task LoginAsync(string address, string username, string password);
    void Logout();
}
