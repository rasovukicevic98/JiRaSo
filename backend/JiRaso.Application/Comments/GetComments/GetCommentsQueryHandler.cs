using JiRaso.Application.Abstractions;
using JiRaso.Application.Comments.Common;
using JiRaso.Application.Common;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace JiRaso.Application.Comments.GetComments;

public class GetCommentsQueryHandler(IAppDbContext dbContext)
    : IRequestHandler<GetCommentsQuery, Result<List<CommentResponse>>>
{
    public async Task<Result<List<CommentResponse>>> Handle(GetCommentsQuery request, CancellationToken cancellationToken)
    {
        var ticketExists = await dbContext.Tickets
            .AnyAsync(t => t.Id == request.TicketId, cancellationToken);
        if (!ticketExists)
        {
            return TicketErrors.NotFound;
        }

        // Spec: chronological order, oldest first.
        var comments = await dbContext.Comments
            .AsNoTracking()
            .Where(c => c.TicketId == request.TicketId)
            .OrderBy(c => c.CreatedAt)
            .Select(c => new CommentResponse(
                c.Id, c.TicketId, c.AuthorUserId, c.Author.Email, c.Body, c.CreatedAt, c.ModifiedAt))
            .ToListAsync(cancellationToken);

        return comments;
    }
}
