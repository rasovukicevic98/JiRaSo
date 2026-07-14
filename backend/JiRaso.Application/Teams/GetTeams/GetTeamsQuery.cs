using JiRaso.Application.Common;
using JiRaso.Application.Teams.Common;
using MediatR;

namespace JiRaso.Application.Teams.GetTeams;

public record GetTeamsQuery() : IRequest<Result<List<TeamResponse>>>;
