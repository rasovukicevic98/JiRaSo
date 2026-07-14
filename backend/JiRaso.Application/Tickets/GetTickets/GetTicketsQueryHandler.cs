using JiRaso.Application.Abstractions;
using JiRaso.Application.Common;
using JiRaso.Application.Tickets.Common;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace JiRaso.Application.Tickets.GetTickets;

public class GetTicketsQueryHandler(IAppDbContext dbContext)
    : IRequestHandler<GetTicketsQuery, Result<List<TicketResponse>>>
{
    public async Task<Result<List<TicketResponse>>> Handle(GetTicketsQuery request, CancellationToken cancellationToken)
    {
        var query = dbContext.Tickets.AsNoTracking();

        if (request.TeamId is not null)
        {
            query = query.Where(t => t.TeamId == request.TeamId);
        }

        // Board filters combine with AND logic.
        if (request.Type is not null)
        {
            query = query.Where(t => t.Type == request.Type);
        }

        if (request.EpicId is not null)
        {
            query = query.Where(t => t.EpicId == request.EpicId);
        }

        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            var search = request.Search.Trim().ToLower();
            query = query.Where(t => t.Title.ToLower().Contains(search));
        }

        // Board rule: most recently modified first.
        var tickets = await query
            .OrderByDescending(t => t.ModifiedAt)
            .Select(t => new TicketResponse(
                t.Id, t.TeamId, t.Type, t.State, t.EpicId,
                t.Title, t.Body, t.CreatedAt, t.ModifiedAt,
                t.CreatedByUserId, t.CreatedByUser.Email, "TCK-" + t.Number))
            .ToListAsync(cancellationToken);

        return tickets;
    }
}
