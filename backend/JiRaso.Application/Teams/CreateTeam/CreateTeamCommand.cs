using JiRaso.Application.Common;
using JiRaso.Application.Teams.Common;
using MediatR;

namespace JiRaso.Application.Teams.CreateTeam;

public record CreateTeamCommand(string Name) : IRequest<Result<TeamResponse>>;
