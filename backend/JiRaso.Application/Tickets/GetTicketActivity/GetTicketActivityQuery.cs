using JiRaso.Application.Common;
using JiRaso.Application.Tickets.Common;
using MediatR;

namespace JiRaso.Application.Tickets.GetTicketActivity;

public record GetTicketActivityQuery(Guid TicketId) : IRequest<Result<List<ActivityResponse>>>;
