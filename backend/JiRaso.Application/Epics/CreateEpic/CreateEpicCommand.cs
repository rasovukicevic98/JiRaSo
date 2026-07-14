using JiRaso.Application.Common;
using JiRaso.Application.Epics.Common;
using MediatR;

namespace JiRaso.Application.Epics.CreateEpic;

public record CreateEpicCommand(Guid TeamId, string Title, string? Description)
    : IRequest<Result<EpicResponse>>;
