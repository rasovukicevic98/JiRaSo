using JiRaso.Application.Abstractions;
using JiRaso.Application.Common;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace JiRaso.Application.Epics.DeleteEpic;

public class DeleteEpicCommandHandler(IAppDbContext dbContext)
    : IRequestHandler<DeleteEpicCommand, Result>
{
    public async Task<Result> Handle(DeleteEpicCommand request, CancellationToken cancellationToken)
    {
        var epic = await dbContext.Epics
            .FirstOrDefaultAsync(e => e.Id == request.Id, cancellationToken);
        if (epic is null)
        {
            return Result.Failure(EpicErrors.NotFound);
        }

        var hasTickets = await dbContext.Tickets
            .AnyAsync(t => t.EpicId == epic.Id, cancellationToken);
        if (hasTickets)
        {
            return Result.Failure(EpicErrors.HasTickets);
        }

        dbContext.Epics.Remove(epic);
        await dbContext.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}
