using JiRaso.Application.Common;
using JiRaso.Application.Teams.Common;
using MediatR;

namespace JiRaso.Application.Teams.GetTeamById;

public record GetTeamByIdQuery(Guid Id) : IRequest<Result<TeamResponse>>;
