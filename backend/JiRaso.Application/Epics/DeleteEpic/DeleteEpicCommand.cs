using JiRaso.Application.Common;
using MediatR;

namespace JiRaso.Application.Epics.DeleteEpic;

public record DeleteEpicCommand(Guid Id) : IRequest<Result>;
