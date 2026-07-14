using JiRaso.Application.Abstractions;
using JiRaso.Application.Common;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace JiRaso.Application.Tickets.DeleteTicket;

public class DeleteTicketCommandHandler(IAppDbContext dbContext)
    : IRequestHandler<DeleteTicketCommand, Result>
{
    public async Task<Result> Handle(DeleteTicketCommand request, CancellationToken cancellationToken)
    {
        var ticket = await dbContext.Tickets
            .FirstOrDefaultAsync(t => t.Id == request.Id, cancellationToken);
        if (ticket is null)
        {
            return Result.Failure(TicketErrors.NotFound);
        }

        // Deleting a ticket cascade-deletes its comments and activity entries
        // (both FKs use DeleteBehavior.Cascade, enforced by EF and the database constraint).
        dbContext.Tickets.Remove(ticket);
        await dbContext.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}
