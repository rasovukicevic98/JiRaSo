using JiRaso.Application.Abstractions;
using JiRaso.Application.Common;
using JiRaso.Application.Epics.Common;
using JiRaso.Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace JiRaso.Application.Epics.CreateEpic;

public class CreateEpicCommandHandler(IAppDbContext dbContext)
    : IRequestHandler<CreateEpicCommand, Result<EpicResponse>>
{
    public async Task<Result<EpicResponse>> Handle(CreateEpicCommand request, CancellationToken cancellationToken)
    {
        var teamExists = await dbContext.Teams
            .AnyAsync(t => t.Id == request.TeamId, cancellationToken);
        if (!teamExists)
        {
            return TeamErrors.NotFound;
        }

        var title = request.Title.Trim();
        var description = request.Description?.Trim();
        if (string.IsNullOrEmpty(description))
        {
            description = null;
        }

        var now = DateTime.UtcNow;
        var epic = new Epic
        {
            Id = Guid.NewGuid(),
            TeamId = request.TeamId,
            Title = title,
            Description = description,
            CreatedAt = now,
            ModifiedAt = now
        };

        dbContext.Epics.Add(epic);
        await dbContext.SaveChangesAsync(cancellationToken);

        // A brand-new epic cannot have tickets yet.
        return new EpicResponse(epic.Id, epic.TeamId, epic.Title, epic.Description, epic.CreatedAt, epic.ModifiedAt, 0);
    }
}
