using JiRaso.Application.Abstractions;
using JiRaso.Application.Common;
using JiRaso.Application.Epics.Common;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace JiRaso.Application.Epics.UpdateEpic;

public class UpdateEpicCommandHandler(IAppDbContext dbContext)
    : IRequestHandler<UpdateEpicCommand, Result<EpicResponse>>
{
    public async Task<Result<EpicResponse>> Handle(UpdateEpicCommand request, CancellationToken cancellationToken)
    {
        var epic = await dbContext.Epics
            .FirstOrDefaultAsync(e => e.Id == request.Id, cancellationToken);
        if (epic is null)
        {
            return EpicErrors.NotFound;
        }

        var title = request.Title.Trim();
        var description = request.Description?.Trim();
        if (string.IsNullOrEmpty(description))
        {
            description = null;
        }

        // ModifiedAt changes only when a value actually changed; saving unchanged values is a no-op.
        var titleChanged = !string.Equals(epic.Title, title, StringComparison.Ordinal);
        var descriptionChanged = !string.Equals(epic.Description, description, StringComparison.Ordinal);

        if (titleChanged || descriptionChanged)
        {
            epic.Title = title;
            epic.Description = description;
            epic.ModifiedAt = DateTime.UtcNow;
            await dbContext.SaveChangesAsync(cancellationToken);
        }

        var ticketCount = await dbContext.Tickets.CountAsync(t => t.EpicId == epic.Id, cancellationToken);

        return new EpicResponse(epic.Id, epic.TeamId, epic.Title, epic.Description, epic.CreatedAt, epic.ModifiedAt, ticketCount);
    }
}
