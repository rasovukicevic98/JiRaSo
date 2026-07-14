using JiRaso.Application.Common;
using JiRaso.Application.Tickets.Common;
using JiRaso.Domain.Enums;
using MediatR;

namespace JiRaso.Application.Tickets.UpdateTicketState;

// Lightweight state-only update for fast drag & drop persistence on the board.
public record UpdateTicketStateCommand(Guid Id, TicketState? State)
    : IRequest<Result<TicketResponse>>;
