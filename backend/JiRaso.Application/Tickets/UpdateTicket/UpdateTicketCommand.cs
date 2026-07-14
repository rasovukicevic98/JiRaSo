using JiRaso.Application.Common;
using JiRaso.Application.Tickets.Common;
using JiRaso.Domain.Enums;
using MediatR;

namespace JiRaso.Application.Tickets.UpdateTicket;

// Full edit: type, team, epic, title, body and state can all change.
// Nullable enums so a missing JSON field fails NotNull validation instead of defaulting silently.
public record UpdateTicketCommand(
    Guid Id,
    Guid TeamId,
    TicketType? Type,
    TicketState? State,
    Guid? EpicId,
    string Title,
    string Body)
    : IRequest<Result<TicketResponse>>;
