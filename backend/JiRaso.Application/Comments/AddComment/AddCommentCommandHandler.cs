using JiRaso.Application.Abstractions;
using JiRaso.Application.Comments.Common;
using JiRaso.Application.Common;
using JiRaso.Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace JiRaso.Application.Comments.AddComment;

public class AddCommentCommandHandler(IAppDbContext dbContext, ICurrentUser currentUser)
    : IRequestHandler<AddCommentCommand, Result<CommentResponse>>
{
    public async Task<Result<CommentResponse>> Handle(AddCommentCommand request, CancellationToken cancellationToken)
    {
        var ticketExists = await dbContext.Tickets
            .AnyAsync(t => t.Id == request.TicketId, cancellationToken);
        if (!ticketExists)
        {
            return TicketErrors.NotFound;
        }

        // Spec: adding a comment must NOT touch Ticket.ModifiedAt (board ordering
        // stays intact), so the ticket entity is intentionally never loaded/modified here.
        var comment = new Comment
        {
            Id = Guid.NewGuid(),
            TicketId = request.TicketId,
            AuthorUserId = currentUser.UserId,
            Body = request.Body.Trim(),
            CreatedAt = DateTime.UtcNow
        };

        dbContext.Comments.Add(comment);
        await dbContext.SaveChangesAsync(cancellationToken);

        var authorEmail = await dbContext.Users
            .Where(u => u.Id == comment.AuthorUserId)
            .Select(u => u.Email)
            .FirstAsync(cancellationToken);

        return new CommentResponse(
            comment.Id, comment.TicketId, comment.AuthorUserId,
            authorEmail, comment.Body, comment.CreatedAt, comment.ModifiedAt);
    }
}
