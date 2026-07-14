using JiRaso.Application.Common;
using JiRaso.Application.Epics.Common;
using MediatR;

namespace JiRaso.Application.Epics.GetEpicById;

public record GetEpicByIdQuery(Guid Id) : IRequest<Result<EpicResponse>>;
