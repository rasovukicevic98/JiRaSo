using JiRaso.Application.Common;
using JiRaso.Application.Epics.Common;
using MediatR;

namespace JiRaso.Application.Epics.UpdateEpic;

// Intentionally no TeamId: an epic's team is fixed at creation and cannot be changed.
public record UpdateEpicCommand(Guid Id, string Title, string? Description)
    : IRequest<Result<EpicResponse>>;
