using JiRaso.Domain.Enums;

namespace JiRaso.Application.Tickets.Common;

public record TicketResponse(
    Guid Id,
    Guid TeamId,
    TicketType Type,
    TicketState State,
    Guid? EpicId,
    string Title,
    string Body,
    DateTime CreatedAt,
    DateTime ModifiedAt,
    Guid CreatedByUserId,
    string CreatedByEmail,
    string Key);
