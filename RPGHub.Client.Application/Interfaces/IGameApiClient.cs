using RPGHub.Client.Application.Models;

namespace RPGHub.Client.Application.Interfaces;

public interface IGameApiClient
{
    Task LoginAsync(string address, string username, string password);
    Task<IReadOnlyList<CharacterSummary>> GetCharactersAsync();
    void Logout();
}
