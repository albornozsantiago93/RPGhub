namespace RPGHub.Client.Application.Models;

public sealed record GameSessionSummary(
    Guid Id,
    string Title,
    string? Description,
    DateTime? ScheduledDate,
    string Status);
