using JiRaso.Application.Abstractions;
using JiRaso.Application.Common;
using JiRaso.Application.Epics.Common;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace JiRaso.Application.Epics.GetEpicById;

public class GetEpicByIdQueryHandler(IAppDbContext dbContext)
    : IRequestHandler<GetEpicByIdQuery, Result<EpicResponse>>
{
    public async Task<Result<EpicResponse>> Handle(GetEpicByIdQuery request, CancellationToken cancellationToken)
    {
        var epic = await dbContext.Epics
            .AsNoTracking()
            .Where(e => e.Id == request.Id)
            // Correlated COUNT subquery: one SQL round-trip, no collections loaded.
            .Select(e => new EpicResponse(
                e.Id, e.TeamId, e.Title, e.Description, e.CreatedAt, e.ModifiedAt,
                dbContext.Tickets.Count(x => x.EpicId == e.Id)))
            .FirstOrDefaultAsync(cancellationToken);

        if (epic is null)
        {
            return EpicErrors.NotFound;
        }

        return epic;
    }
}
