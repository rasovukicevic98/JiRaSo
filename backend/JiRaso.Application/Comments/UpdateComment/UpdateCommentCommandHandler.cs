using JiRaso.Application.Abstractions;
using JiRaso.Application.Comments.Common;
using JiRaso.Application.Common;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace JiRaso.Application.Comments.UpdateComment;

public class UpdateCommentCommandHandler(IAppDbContext dbContext, ICurrentUser currentUser)
    : IRequestHandler<UpdateCommentCommand, Result<CommentResponse>>
{
    public async Task<Result<CommentResponse>> Handle(UpdateCommentCommand request, CancellationToken cancellationToken)
    {
        var comment = await dbContext.Comments
            .FirstOrDefaultAsync(
                c => c.Id == request.CommentId && c.TicketId == request.TicketId,
                cancellationToken);
        if (comment is null)
        {
            return CommentErrors.NotFound;
        }

        if (comment.AuthorUserId != currentUser.UserId)
        {
            return CommentErrors.NotAuthor;
        }

        var body = request.Body.Trim();

        // ModifiedAt is set only when the body actually changed; saving the same text is a no-op.
        // Editing a comment must NOT touch Ticket.ModifiedAt (same rule as adding one).
        if (!string.Equals(comment.Body, body, StringComparison.Ordinal))
        {
            comment.Body = body;
            comment.ModifiedAt = DateTime.UtcNow;
            await dbContext.SaveChangesAsync(cancellationToken);
        }

        var authorEmail = await dbContext.Users
            .Where(u => u.Id == comment.AuthorUserId)
            .Select(u => u.Email)
            .FirstAsync(cancellationToken);

        return new CommentResponse(
            comment.Id, comment.TicketId, comment.AuthorUserId,
            authorEmail, comment.Body, comment.CreatedAt, comment.ModifiedAt);
    }
}
