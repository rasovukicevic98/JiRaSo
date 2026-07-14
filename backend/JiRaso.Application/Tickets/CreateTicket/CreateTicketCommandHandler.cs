using JiRaso.Application.Abstractions;
using JiRaso.Application.Common;
using JiRaso.Application.Tickets.Common;
using JiRaso.Domain.Entities;
using JiRaso.Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace JiRaso.Application.Tickets.CreateTicket;

public class CreateTicketCommandHandler(IAppDbContext dbContext, ICurrentUser currentUser)
    : IRequestHandler<CreateTicketCommand, Result<TicketResponse>>
{
    public async Task<Result<TicketResponse>> Handle(CreateTicketCommand request, CancellationToken cancellationToken)
    {
        var teamExists = await dbContext.Teams
            .AnyAsync(t => t.Id == request.TeamId, cancellationToken);
        if (!teamExists)
        {
            return TeamErrors.NotFound;
        }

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

        var now = DateTime.UtcNow;
        var ticket = new Ticket
        {
            Id = Guid.NewGuid(),
            TeamId = request.TeamId,
            Type = request.Type!.Value,
            State = request.State ?? TicketState.New,
            EpicId = request.EpicId,
            Title = request.Title.Trim(),
            Body = request.Body.Trim(),
            CreatedAt = now,
            ModifiedAt = now,
            CreatedByUserId = currentUser.UserId
        };

        dbContext.Tickets.Add(ticket);

        // Activity trail starts with a single "created" entry, saved atomically with the ticket.
        dbContext.TicketActivities.Add(
            TicketActivityHelper.Activity(ticket.Id, currentUser.UserId, "created"));

        // The response is built after SaveChanges so the database-generated Number is populated.
        await dbContext.SaveChangesAsync(cancellationToken);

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
