using JiRaso.Application.Abstractions;
using JiRaso.Application.Common;
using JiRaso.Application.Tickets.Common;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace JiRaso.Application.Tickets.UpdateTicketState;

public class UpdateTicketStateCommandHandler(IAppDbContext dbContext, ICurrentUser currentUser)
    : IRequestHandler<UpdateTicketStateCommand, Result<TicketResponse>>
{
    public async Task<Result<TicketResponse>> Handle(UpdateTicketStateCommand request, CancellationToken cancellationToken)
    {
        var ticket = await dbContext.Tickets
            .FirstOrDefaultAsync(t => t.Id == request.Id, cancellationToken);
        if (ticket is null)
        {
            return TicketErrors.NotFound;
        }

        // ModifiedAt changes only when the state actually changed; dropping a card
        // back onto its own column is a no-op.
        if (ticket.State != request.State!.Value)
        {
            // Activity entry only for a real state change, saved atomically with the ticket.
            dbContext.TicketActivities.Add(TicketActivityHelper.Activity(
                ticket.Id, currentUser.UserId, "state",
                TicketActivityHelper.EnumValue(ticket.State),
                TicketActivityHelper.EnumValue(request.State.Value)));

            ticket.State = request.State.Value;
            ticket.ModifiedAt = DateTime.UtcNow;
            await dbContext.SaveChangesAsync(cancellationToken);
        }

        var createdByEmail = await dbContext.Users
            .Where(u => u.Id == ticket.CreatedByUserId)
            .Select(u => u.Email)
            .FirstAsync(cancellationToken);

        return new TicketResponse(
            ticket.Id, ticket.TeamId, ticket.Type, ticket.State, ticket.EpicId,
            ticket.Title, ticket.Body, ticket.CreatedAt, ticket.ModifiedAt,
            ticket.CreatedByUserId, createdByEmail, "TCK-" + ticket.Number);
    }
}
