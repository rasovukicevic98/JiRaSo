using JiRaso.Application.Common;
using MediatR;

namespace JiRaso.Application.Comments.DeleteComment;

public record DeleteCommentCommand(Guid TicketId, Guid CommentId) : IRequest<Result>;
