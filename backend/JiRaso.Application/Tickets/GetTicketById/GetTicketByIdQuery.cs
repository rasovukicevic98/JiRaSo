using JiRaso.Application.Common;
using JiRaso.Application.Tickets.Common;
using MediatR;

namespace JiRaso.Application.Tickets.GetTicketById;

public record GetTicketByIdQuery(Guid Id) : IRequest<Result<TicketResponse>>;
