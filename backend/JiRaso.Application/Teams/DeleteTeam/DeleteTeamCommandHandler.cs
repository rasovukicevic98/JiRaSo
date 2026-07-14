using JiRaso.Application.Abstractions;
using JiRaso.Application.Common;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace JiRaso.Application.Teams.DeleteTeam;

public class DeleteTeamCommandHandler(IAppDbContext dbContext)
    : IRequestHandler<DeleteTeamCommand, Result>
{
    public async Task<Result> Handle(DeleteTeamCommand request, CancellationToken cancellationToken)
    {
        var team = await dbContext.Teams
            .FirstOrDefaultAsync(t => t.Id == request.Id, cancellationToken);
        if (team is null)
        {
            return Result.Failure(TeamErrors.NotFound);
        }

        var hasEpics = await dbContext.Epics
            .AnyAsync(e => e.TeamId == team.Id, cancellationToken);
        if (hasEpics)
        {
            return Result.Failure(TeamErrors.HasDependencies);
        }

        var hasTickets = await dbContext.Tickets
            .AnyAsync(t => t.TeamId == team.Id, cancellationToken);
        if (hasTickets)
        {
            return Result.Failure(TeamErrors.HasDependencies);
        }

        dbContext.Teams.Remove(team);
        await dbContext.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}
