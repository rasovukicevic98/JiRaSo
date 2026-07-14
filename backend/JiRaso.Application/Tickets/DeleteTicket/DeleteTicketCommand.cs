using JiRaso.Application.Common;
using MediatR;

namespace JiRaso.Application.Tickets.DeleteTicket;

public record DeleteTicketCommand(Guid Id) : IRequest<Result>;
