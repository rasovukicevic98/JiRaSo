using JiRaso.Application.Abstractions;
using JiRaso.Application.Common;
using JiRaso.Application.Teams.Common;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace JiRaso.Application.Teams.GetTeamById;

public class GetTeamByIdQueryHandler(IAppDbContext dbContext)
    : IRequestHandler<GetTeamByIdQuery, Result<TeamResponse>>
{
    public async Task<Result<TeamResponse>> Handle(GetTeamByIdQuery request, CancellationToken cancellationToken)
    {
        var team = await dbContext.Teams
            .AsNoTracking()
            .Where(t => t.Id == request.Id)
            // Correlated COUNT subqueries: one SQL round-trip, no collections loaded.
            .Select(t => new TeamResponse(
                t.Id, t.Name, t.CreatedAt, t.ModifiedAt,
                dbContext.Tickets.Count(x => x.TeamId == t.Id),
                dbContext.Epics.Count(x => x.TeamId == t.Id)))
            .FirstOrDefaultAsync(cancellationToken);

        if (team is null)
        {
            return TeamErrors.NotFound;
        }

        return team;
    }
}
