using JiRaso.Application.Common;
using JiRaso.Application.Tickets.Common;
using JiRaso.Domain.Enums;
using MediatR;

namespace JiRaso.Application.Tickets.CreateTicket;

// Type and State are nullable so that a missing/omitted JSON field fails NotNull validation
// instead of silently defaulting to the first enum member. State is optional: null means New.
public record CreateTicketCommand(
    Guid TeamId,
    TicketType? Type,
    TicketState? State,
    Guid? EpicId,
    string Title,
    string Body)
    : IRequest<Result<TicketResponse>>;
