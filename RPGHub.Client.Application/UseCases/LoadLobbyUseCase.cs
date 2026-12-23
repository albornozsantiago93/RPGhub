using RPGHub.Client.Application.Interfaces;
using RPGHub.Client.Application.Models;

namespace RPGHub.Client.Application.UseCases;

public sealed class LoadLobbyUseCase
{
    private readonly ICharacterGateway _characters;
    private readonly IGameSessionGateway _sessions;

    public LoadLobbyUseCase(ICharacterGateway characters, IGameSessionGateway sessions)
    {
        _characters = characters;
        _sessions = sessions;
    }

    public async Task<LobbyData> ExecuteAsync()
    {
        var characters = _characters.GetMyCharactersAsync();
        var sessions = _sessions.GetGameSessionsAsync();
        await Task.WhenAll(characters, sessions);

        return new LobbyData(await characters, await sessions);
    }

    public async Task<CharacterSummary> GetCharacterAsync(Guid id)
    {
        CharacterSummary character = await _characters.GetCharacterByIdAsync(id);
        return character;
    }
}
