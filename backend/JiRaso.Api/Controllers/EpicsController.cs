using JiRaso.Api.Extensions;
using JiRaso.Application.Epics.CreateEpic;
using JiRaso.Application.Epics.DeleteEpic;
using JiRaso.Application.Epics.GetEpicById;
using JiRaso.Application.Epics.GetEpics;
using JiRaso.Application.Epics.UpdateEpic;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace JiRaso.Api.Controllers;

[ApiController]
[Route("api/epics")]
public class EpicsController(ISender sender) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetEpics([FromQuery] Guid? teamId, CancellationToken cancellationToken)
    {
        var result = await sender.Send(new GetEpicsQuery(teamId), cancellationToken);
        return result.ToActionResult();
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetEpicById(Guid id, CancellationToken cancellationToken)
    {
        var result = await sender.Send(new GetEpicByIdQuery(id), cancellationToken);
        return result.ToActionResult();
    }

    [HttpPost]
    public async Task<IActionResult> CreateEpic(
        [FromBody] CreateEpicCommand command,
        CancellationToken cancellationToken)
    {
        var result = await sender.Send(command, cancellationToken);
        return result.ToActionResult(response =>
            CreatedAtAction(nameof(GetEpicById), new { id = response.Id }, response));
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> UpdateEpic(
        Guid id,
        [FromBody] UpdateEpicRequest request,
        CancellationToken cancellationToken)
    {
        // The request intentionally has no TeamId: an epic's team is fixed at creation.
        var result = await sender.Send(
            new UpdateEpicCommand(id, request.Title, request.Description), cancellationToken);
        return result.ToActionResult();
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> DeleteEpic(Guid id, CancellationToken cancellationToken)
    {
        var result = await sender.Send(new DeleteEpicCommand(id), cancellationToken);
        return result.ToActionResult(NoContent);
    }
}

public record UpdateEpicRequest(string Title, string? Description);
