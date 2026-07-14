using JiRaso.Api.Extensions;
using JiRaso.Application.Comments.AddComment;
using JiRaso.Application.Comments.DeleteComment;
using JiRaso.Application.Comments.GetComments;
using JiRaso.Application.Comments.UpdateComment;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace JiRaso.Api.Controllers;

// Comments are a sub-resource of tickets. Only the author may edit or delete a comment (403 otherwise).
[ApiController]
[Route("api/tickets/{ticketId:guid}/comments")]
public class CommentsController(ISender sender) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetComments(Guid ticketId, CancellationToken cancellationToken)
    {
        var result = await sender.Send(new GetCommentsQuery(ticketId), cancellationToken);
        return result.ToActionResult();
    }

    [HttpPost]
    public async Task<IActionResult> AddComment(
        Guid ticketId,
        [FromBody] AddCommentRequest request,
        CancellationToken cancellationToken)
    {
        var result = await sender.Send(new AddCommentCommand(ticketId, request.Body), cancellationToken);
        return result.ToActionResult(response =>
            CreatedAtAction(nameof(GetComments), new { ticketId = response.TicketId }, response));
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> UpdateComment(
        Guid ticketId,
        Guid id,
        [FromBody] UpdateCommentRequest request,
        CancellationToken cancellationToken)
    {
        var result = await sender.Send(new UpdateCommentCommand(ticketId, id, request.Body), cancellationToken);
        return result.ToActionResult();
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> DeleteComment(
        Guid ticketId,
        Guid id,
        CancellationToken cancellationToken)
    {
        var result = await sender.Send(new DeleteCommentCommand(ticketId, id), cancellationToken);
        return result.ToActionResult(NoContent);
    }
}

public record AddCommentRequest(string Body);

public record UpdateCommentRequest(string Body);
