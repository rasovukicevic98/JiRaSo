using JiRaso.Application.Abstractions;
using JiRaso.Application.Common;
using JiRaso.Application.Tickets.Common;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace JiRaso.Application.Tickets.GetTicketById;

public class GetTicketByIdQueryHandler(IAppDbContext dbContext)
    : IRequestHandler<GetTicketByIdQuery, Result<TicketResponse>>
{
    public async Task<Result<TicketResponse>> Handle(GetTicketByIdQuery request, CancellationToken cancellationToken)
    {
        var ticket = await dbContext.Tickets
            .AsNoTracking()
            .Where(t => t.Id == request.Id)
            .Select(t => new TicketResponse(
                t.Id, t.TeamId, t.Type, t.State, t.EpicId,
                t.Title, t.Body, t.CreatedAt, t.ModifiedAt,
                t.CreatedByUserId, t.CreatedByUser.Email, "TCK-" + t.Number))
            .FirstOrDefaultAsync(cancellationToken);

        if (ticket is null)
        {
            return TicketErrors.NotFound;
        }

        return ticket;
    }
}
