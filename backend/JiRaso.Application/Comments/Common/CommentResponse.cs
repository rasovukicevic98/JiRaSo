namespace JiRaso.Application.Comments.Common;

public record CommentResponse(
    Guid Id,
    Guid TicketId,
    Guid AuthorUserId,
    string AuthorEmail,
    string Body,
    DateTime CreatedAt,
    DateTime? ModifiedAt);
