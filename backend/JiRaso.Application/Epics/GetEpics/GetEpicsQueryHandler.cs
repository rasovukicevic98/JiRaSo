using JiRaso.Application.Abstractions;
using JiRaso.Application.Common;
using JiRaso.Application.Epics.Common;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace JiRaso.Application.Epics.GetEpics;

public class GetEpicsQueryHandler(IAppDbContext dbContext)
    : IRequestHandler<GetEpicsQuery, Result<List<EpicResponse>>>
{
    public async Task<Result<List<EpicResponse>>> Handle(GetEpicsQuery request, CancellationToken cancellationToken)
    {
        var query = dbContext.Epics.AsNoTracking();

        if (request.TeamId is not null)
        {
            query = query.Where(e => e.TeamId == request.TeamId);
        }

        var epics = await query
            .OrderBy(e => e.Title)
            // Correlated COUNT subquery: one SQL round-trip, no collections loaded.
            .Select(e => new EpicResponse(
                e.Id, e.TeamId, e.Title, e.Description, e.CreatedAt, e.ModifiedAt,
                dbContext.Tickets.Count(x => x.EpicId == e.Id)))
            .ToListAsync(cancellationToken);

        return epics;
    }
}
