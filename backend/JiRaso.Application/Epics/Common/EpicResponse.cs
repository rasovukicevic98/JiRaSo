namespace JiRaso.Application.Epics.Common;

public record EpicResponse(
    Guid Id,
    Guid TeamId,
    string Title,
    string? Description,
    DateTime CreatedAt,
    DateTime ModifiedAt,
    int TicketCount);
