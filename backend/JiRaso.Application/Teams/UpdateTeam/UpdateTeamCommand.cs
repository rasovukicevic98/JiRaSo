using JiRaso.Application.Common;
using JiRaso.Application.Teams.Common;
using MediatR;

namespace JiRaso.Application.Teams.UpdateTeam;

public record UpdateTeamCommand(Guid Id, string Name) : IRequest<Result<TeamResponse>>;
