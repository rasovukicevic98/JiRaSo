namespace JiRaso.Application.Teams.Common;

public record TeamResponse(
    Guid Id,
    string Name,
    DateTime CreatedAt,
    DateTime ModifiedAt,
    int TicketCount,
    int EpicCount);
