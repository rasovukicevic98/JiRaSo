using JiRaso.Application.Abstractions;
using JiRaso.Application.Common;
using JiRaso.Application.Tickets.Common;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace JiRaso.Application.Tickets.UpdateTicket;

public class UpdateTicketCommandHandler(IAppDbContext dbContext, ICurrentUser currentUser)
    : IRequestHandler<UpdateTicketCommand, Result<TicketResponse>>
{
    public async Task<Result<TicketResponse>> Handle(UpdateTicketCommand request, CancellationToken cancellationToken)
    {
        var ticket = await dbContext.Tickets
            .FirstOrDefaultAsync(t => t.Id == request.Id, cancellationToken);
        if (ticket is null)
        {
            return TicketErrors.NotFound;
        }

        var teamExists = await dbContext.Teams
            .AnyAsync(t => t.Id == request.TeamId, cancellationToken);
        if (!teamExists)
        {
            return TeamErrors.NotFound;
        }

        // The epic must belong to the ticket's (possibly new) team; the backend rejects
        // cross-team epics regardless of what the frontend sends.
        if (request.EpicId is not null)
        {
            var epicTeamId = await dbContext.Epics
                .Where(e => e.Id == request.EpicId)
                .Select(e => (Guid?)e.TeamId)
                .FirstOrDefaultAsync(cancellationToken);
            if (epicTeamId is null)
            {
                return EpicErrors.NotFound;
            }

            if (epicTeamId != request.TeamId)
            {
                return TicketErrors.EpicTeamMismatch;
            }
        }

        var title = request.Title.Trim();
        var body = request.Body.Trim();

        // ModifiedAt changes only when a value actually changed; saving unchanged values is a no-op.
        var changed =
            ticket.TeamId != request.TeamId ||
            ticket.Type != request.Type!.Value ||
            ticket.State != request.State!.Value ||
            ticket.EpicId != request.EpicId ||
            !string.Equals(ticket.Title, title, StringComparison.Ordinal) ||
            !string.Equals(ticket.Body, body, StringComparison.Ordinal);

        if (changed)
        {
            // One activity entry per actually-changed field, saved atomically with the ticket.
            // Enum values are recorded in canonical snake_case; body content is never recorded
            // (it can be huge) - the bare "body" entry is signal enough.
            if (ticket.State != request.State!.Value)
            {
                dbContext.TicketActivities.Add(TicketActivityHelper.Activity(
                    ticket.Id, currentUser.UserId, "state",
                    TicketActivityHelper.EnumValue(ticket.State),
                    TicketActivityHelper.EnumValue(request.State.Value)));
            }

            if (ticket.Type != request.Type!.Value)
            {
                dbContext.TicketActivities.Add(TicketActivityHelper.Activity(
                    ticket.Id, currentUser.UserId, "type",
                    TicketActivityHelper.EnumValue(ticket.Type),
                    TicketActivityHelper.EnumValue(request.Type.Value)));
            }

            if (ticket.TeamId != request.TeamId)
            {
                dbContext.TicketActivities.Add(TicketActivityHelper.Activity(
                    ticket.Id, currentUser.UserId, "team",
                    ticket.TeamId.ToString(), request.TeamId.ToString()));
            }

            if (ticket.EpicId != request.EpicId)
            {
                dbContext.TicketActivities.Add(TicketActivityHelper.Activity(
                    ticket.Id, currentUser.UserId, "epic",
                    ticket.EpicId?.ToString(), request.EpicId?.ToString()));
            }

            if (!string.Equals(ticket.Title, title, StringComparison.Ordinal))
            {
                dbContext.TicketActivities.Add(TicketActivityHelper.Activity(
                    ticket.Id, currentUser.UserId, "title", ticket.Title, title));
            }

            if (!string.Equals(ticket.Body, body, StringComparison.Ordinal))
            {
                dbContext.TicketActivities.Add(TicketActivityHelper.Activity(
                    ticket.Id, currentUser.UserId, "body"));
            }

            ticket.TeamId = request.TeamId;
            ticket.Type = request.Type!.Value;
            ticket.State = request.State!.Value;
            ticket.EpicId = request.EpicId;
            ticket.Title = title;
            ticket.Body = body;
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
