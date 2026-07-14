using JiRaso.Application.Abstractions;
using JiRaso.Application.Common;
using JiRaso.Application.Teams.Common;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace JiRaso.Application.Teams.UpdateTeam;

public class UpdateTeamCommandHandler(IAppDbContext dbContext)
    : IRequestHandler<UpdateTeamCommand, Result<TeamResponse>>
{
    public async Task<Result<TeamResponse>> Handle(UpdateTeamCommand request, CancellationToken cancellationToken)
    {
        var team = await dbContext.Teams
            .FirstOrDefaultAsync(t => t.Id == request.Id, cancellationToken);
        if (team is null)
        {
            return TeamErrors.NotFound;
        }

        var name = request.Name.Trim();

        // Case-sensitive comparison: changing only the casing still counts as a change.
        if (!string.Equals(team.Name, name, StringComparison.Ordinal))
        {
            var nameLower = name.ToLowerInvariant();
            var nameTaken = await dbContext.Teams
                .AnyAsync(t => t.Id != team.Id && t.Name.ToLower() == nameLower, cancellationToken);
            if (nameTaken)
            {
                return TeamErrors.DuplicateName;
            }

            team.Name = name;
            team.ModifiedAt = DateTime.UtcNow;
            await dbContext.SaveChangesAsync(cancellationToken);
        }

        var ticketCount = await dbContext.Tickets.CountAsync(t => t.TeamId == team.Id, cancellationToken);
        var epicCount = await dbContext.Epics.CountAsync(e => e.TeamId == team.Id, cancellationToken);

        return new TeamResponse(team.Id, team.Name, team.CreatedAt, team.ModifiedAt, ticketCount, epicCount);
    }
}
