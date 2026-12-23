using RPGHub.Client.Application.Interfaces;
using RPGHub.Client.Application.Models;
using RPGHub.Client.Application.UseCases;
using Xunit;

namespace RPGHub.Client.Tests.UseCases;

public sealed class LoadLobbyUseCaseTests
{
    [Fact]
    public async Task ExecuteAsync_ReturnsCharactersAndSessions()
    {
        var characters = new CharacterStub();
        var sessions = new SessionStub();
        var useCase = new LoadLobbyUseCase(characters, sessions);

        var result = await useCase.ExecuteAsync();

        Assert.Single(result.Characters);
        Assert.Single(result.Sessions);
        Assert.Equal("Aria", result.Characters[0].Name);
        Assert.Equal("The Crossing", result.Sessions[0].Title);
    }

    [Fact]
    public async Task GetCharacterAsync_UsesSelectedCharacterId()
    {
        var characters = new CharacterStub();
        var useCase = new LoadLobbyUseCase(characters, new SessionStub());

        var result = await useCase.GetCharacterAsync(characters.Id);

        Assert.Equal(characters.Id, result.Id);
        Assert.Equal(characters.Id, characters.RequestedId);
    }

    private sealed class CharacterStub : ICharacterGateway
    {
        public Guid Id { get; } = Guid.NewGuid();
        public Guid? RequestedId { get; private set; }

        public Task<IReadOnlyList<CharacterSummary>> GetMyCharactersAsync() =>
            Task.FromResult<IReadOnlyList<CharacterSummary>>([new(Id, "Aria", "Ranger", "Elf", 4)]);

        public Task<CharacterSummary> GetCharacterByIdAsync(Guid id)
        {
            RequestedId = id;
            return Task.FromResult(new CharacterSummary(id, "Aria", "Ranger", "Elf", 4));
        }
    }

    private sealed class SessionStub : IGameSessionGateway
    {
        public Task<IReadOnlyList<GameSessionSummary>> GetGameSessionsAsync() =>
            Task.FromResult<IReadOnlyList<GameSessionSummary>>(
                [new(Guid.NewGuid(), "The Crossing", null, null, "Pending")]);
    }
}
