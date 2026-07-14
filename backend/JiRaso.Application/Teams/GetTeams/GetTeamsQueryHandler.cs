using JiRaso.Application.Abstractions;
using JiRaso.Application.Common;
using JiRaso.Application.Teams.Common;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace JiRaso.Application.Teams.GetTeams;

public class GetTeamsQueryHandler(IAppDbContext dbContext)
    : IRequestHandler<GetTeamsQuery, Result<List<TeamResponse>>>
{
    public async Task<Result<List<TeamResponse>>> Handle(GetTeamsQuery request, CancellationToken cancellationToken)
    {
        var teams = await dbContext.Teams
            .AsNoTracking()
            .OrderBy(t => t.Name)
            // Correlated COUNT subqueries: one SQL round-trip, no collections loaded.
            .Select(t => new TeamResponse(
                t.Id, t.Name, t.CreatedAt, t.ModifiedAt,
                dbContext.Tickets.Count(x => x.TeamId == t.Id),
                dbContext.Epics.Count(x => x.TeamId == t.Id)))
            .ToListAsync(cancellationToken);

        return teams;
    }
}
