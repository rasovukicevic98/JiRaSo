using JiRaso.Application.Abstractions;
using JiRaso.Application.Common;
using JiRaso.Application.Teams.Common;
using JiRaso.Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace JiRaso.Application.Teams.CreateTeam;

public class CreateTeamCommandHandler(IAppDbContext dbContext)
    : IRequestHandler<CreateTeamCommand, Result<TeamResponse>>
{
    public async Task<Result<TeamResponse>> Handle(CreateTeamCommand request, CancellationToken cancellationToken)
    {
        // Original casing is preserved; uniqueness is enforced case-insensitively.
        var name = request.Name.Trim();
        var nameLower = name.ToLowerInvariant();

        var nameExists = await dbContext.Teams
            .AnyAsync(t => t.Name.ToLower() == nameLower, cancellationToken);
        if (nameExists)
        {
            return TeamErrors.DuplicateName;
        }

        var now = DateTime.UtcNow;
        var team = new Team
        {
            Id = Guid.NewGuid(),
            Name = name,
            CreatedAt = now,
            ModifiedAt = now
        };

        dbContext.Teams.Add(team);
        await dbContext.SaveChangesAsync(cancellationToken);

        // A brand-new team cannot have tickets or epics yet.
        return new TeamResponse(team.Id, team.Name, team.CreatedAt, team.ModifiedAt, 0, 0);
    }
}
