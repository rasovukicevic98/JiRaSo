namespace JiRaso.Application.Tickets.Common;

public record ActivityResponse(
    Guid Id,
    Guid TicketId,
    Guid UserId,
    string UserEmail,
    string Field,
    string? OldValue,
    string? NewValue,
    DateTime CreatedAt);
