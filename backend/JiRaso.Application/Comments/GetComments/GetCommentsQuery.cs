using JiRaso.Application.Comments.Common;
using JiRaso.Application.Common;
using MediatR;

namespace JiRaso.Application.Comments.GetComments;

public record GetCommentsQuery(Guid TicketId)
    : IRequest<Result<List<CommentResponse>>>;
