using JiRaso.Application.Comments.Common;
using JiRaso.Application.Common;
using MediatR;

namespace JiRaso.Application.Comments.AddComment;

public record AddCommentCommand(Guid TicketId, string Body)
    : IRequest<Result<CommentResponse>>;
