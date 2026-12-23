namespace RPGHub.Client.Application.Models;

public sealed record CharacterSummary(
    Guid Id,
    string Name,
    string Class,
    string Race,
    int Level,
    string? Description = null,
    string? Stats = null,
    string? Inventory = null);
