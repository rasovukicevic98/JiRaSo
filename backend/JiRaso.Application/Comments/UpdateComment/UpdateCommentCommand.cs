using JiRaso.Application.Comments.Common;
using JiRaso.Application.Common;
using MediatR;

namespace JiRaso.Application.Comments.UpdateComment;

public record UpdateCommentCommand(Guid TicketId, Guid CommentId, string Body)
    : IRequest<Result<CommentResponse>>;
