using JiRaso.Application.Abstractions;
using JiRaso.Application.Common;
using JiRaso.Application.Tickets.Common;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace JiRaso.Application.Tickets.GetTicketActivity;

public class GetTicketActivityQueryHandler(IAppDbContext dbContext)
    : IRequestHandler<GetTicketActivityQuery, Result<List<ActivityResponse>>>
{
    public async Task<Result<List<ActivityResponse>>> Handle(
        GetTicketActivityQuery request,
        CancellationToken cancellationToken)
    {
        var ticketExists = await dbContext.Tickets
            .AnyAsync(t => t.Id == request.TicketId, cancellationToken);
        if (!ticketExists)
        {
            return TicketErrors.NotFound;
        }

        // Activity feed convention: newest first.
        var activities = await dbContext.TicketActivities
            .AsNoTracking()
            .Where(a => a.TicketId == request.TicketId)
            .OrderByDescending(a => a.CreatedAt)
            .Select(a => new ActivityResponse(
                a.Id, a.TicketId, a.UserId, a.User.Email,
                a.Field, a.OldValue, a.NewValue, a.CreatedAt))
            .ToListAsync(cancellationToken);

        return activities;
    }
}
