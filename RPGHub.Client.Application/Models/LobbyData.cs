namespace RPGHub.Client.Application.Models;

public sealed record LobbyData(
    IReadOnlyList<CharacterSummary> Characters,
    IReadOnlyList<GameSessionSummary> Sessions);
