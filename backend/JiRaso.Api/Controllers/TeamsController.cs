using JiRaso.Api.Extensions;
using JiRaso.Application.Teams.CreateTeam;
using JiRaso.Application.Teams.DeleteTeam;
using JiRaso.Application.Teams.GetTeamById;
using JiRaso.Application.Teams.GetTeams;
using JiRaso.Application.Teams.UpdateTeam;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace JiRaso.Api.Controllers;

[ApiController]
[Route("api/teams")]
public class TeamsController(ISender sender) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetTeams(CancellationToken cancellationToken)
    {
        var result = await sender.Send(new GetTeamsQuery(), cancellationToken);
        return result.ToActionResult();
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetTeamById(Guid id, CancellationToken cancellationToken)
    {
        var result = await sender.Send(new GetTeamByIdQuery(id), cancellationToken);
        return result.ToActionResult();
    }

    [HttpPost]
    public async Task<IActionResult> CreateTeam(
        [FromBody] CreateTeamCommand command,
        CancellationToken cancellationToken)
    {
        var result = await sender.Send(command, cancellationToken);
        return result.ToActionResult(response =>
            CreatedAtAction(nameof(GetTeamById), new { id = response.Id }, response));
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> UpdateTeam(
        Guid id,
        [FromBody] UpdateTeamRequest request,
        CancellationToken cancellationToken)
    {
        var result = await sender.Send(new UpdateTeamCommand(id, request.Name), cancellationToken);
        return result.ToActionResult();
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> DeleteTeam(Guid id, CancellationToken cancellationToken)
    {
        var result = await sender.Send(new DeleteTeamCommand(id), cancellationToken);
        return result.ToActionResult(NoContent);
    }
}

public record UpdateTeamRequest(string Name);
