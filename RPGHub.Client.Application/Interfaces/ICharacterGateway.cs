using RPGHub.Client.Application.Models;

namespace RPGHub.Client.Application.Interfaces;

public interface ICharacterGateway
{
    Task<IReadOnlyList<CharacterSummary>> GetMyCharactersAsync();
    Task<CharacterSummary> GetCharacterByIdAsync(Guid id);
}
