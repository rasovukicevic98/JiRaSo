using JiRaso.Application.Abstractions;
using JiRaso.Application.Common;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace JiRaso.Application.Comments.DeleteComment;

public class DeleteCommentCommandHandler(IAppDbContext dbContext, ICurrentUser currentUser)
    : IRequestHandler<DeleteCommentCommand, Result>
{
    public async Task<Result> Handle(DeleteCommentCommand request, CancellationToken cancellationToken)
    {
        var comment = await dbContext.Comments
            .FirstOrDefaultAsync(
                c => c.Id == request.CommentId && c.TicketId == request.TicketId,
                cancellationToken);
        if (comment is null)
        {
            return Result.Failure(CommentErrors.NotFound);
        }

        if (comment.AuthorUserId != currentUser.UserId)
        {
            return Result.Failure(CommentErrors.NotAuthor);
        }

        // Deleting a comment must NOT touch Ticket.ModifiedAt.
        dbContext.Comments.Remove(comment);
        await dbContext.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}
