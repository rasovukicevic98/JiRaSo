using JiRaso.Application.Common;
using JiRaso.Application.Epics.Common;
using MediatR;

namespace JiRaso.Application.Epics.GetEpics;

public record GetEpicsQuery(Guid? TeamId) : IRequest<Result<List<EpicResponse>>>;
