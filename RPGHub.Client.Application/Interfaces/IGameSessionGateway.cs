using RPGHub.Client.Application.Models;

namespace RPGHub.Client.Application.Interfaces;

public interface IGameSessionGateway
{
    Task<IReadOnlyList<GameSessionSummary>> GetGameSessionsAsync();
}
