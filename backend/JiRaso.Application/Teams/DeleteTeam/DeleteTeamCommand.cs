using JiRaso.Application.Common;
using MediatR;

namespace JiRaso.Application.Teams.DeleteTeam;

public record DeleteTeamCommand(Guid Id) : IRequest<Result>;
