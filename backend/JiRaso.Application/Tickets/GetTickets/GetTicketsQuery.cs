using JiRaso.Application.Common;
using JiRaso.Application.Tickets.Common;
using JiRaso.Domain.Enums;
using MediatR;

namespace JiRaso.Application.Tickets.GetTickets;

public record GetTicketsQuery(
    Guid? TeamId,
    TicketType? Type,
    Guid? EpicId,
    string? Search) : IRequest<Result<List<TicketResponse>>>;
