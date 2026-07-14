using JiRaso.Api.Extensions;
using JiRaso.Application.Tickets.CreateTicket;
using JiRaso.Application.Tickets.DeleteTicket;
using JiRaso.Application.Tickets.GetTicketActivity;
using JiRaso.Application.Tickets.GetTicketById;
using JiRaso.Application.Tickets.GetTickets;
using JiRaso.Application.Tickets.UpdateTicket;
using JiRaso.Application.Tickets.UpdateTicketState;
using JiRaso.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace JiRaso.Api.Controllers;

[ApiController]
[Route("api/tickets")]
public class TicketsController(ISender sender) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetTickets(
        [FromQuery] Guid? teamId,
        [FromQuery] TicketType? type,
        [FromQuery] Guid? epicId,
        [FromQuery] string? search,
        CancellationToken cancellationToken)
    {
        var result = await sender.Send(new GetTicketsQuery(teamId, type, epicId, search), cancellationToken);
        return result.ToActionResult();
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetTicketById(Guid id, CancellationToken cancellationToken)
    {
        var result = await sender.Send(new GetTicketByIdQuery(id), cancellationToken);
        return result.ToActionResult();
    }

    [HttpPost]
    public async Task<IActionResult> CreateTicket(
        [FromBody] CreateTicketCommand command,
        CancellationToken cancellationToken)
    {
        var result = await sender.Send(command, cancellationToken);
        return result.ToActionResult(response =>
            CreatedAtAction(nameof(GetTicketById), new { id = response.Id }, response));
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> UpdateTicket(
        Guid id,
        [FromBody] UpdateTicketRequest request,
        CancellationToken cancellationToken)
    {
        var result = await sender.Send(
            new UpdateTicketCommand(
                id, request.TeamId, request.Type, request.State, request.EpicId, request.Title, request.Body),
            cancellationToken);
        return result.ToActionResult();
    }

    [HttpPatch("{id:guid}/state")]
    public async Task<IActionResult> UpdateTicketState(
        Guid id,
        [FromBody] UpdateTicketStateRequest request,
        CancellationToken cancellationToken)
    {
        var result = await sender.Send(new UpdateTicketStateCommand(id, request.State), cancellationToken);
        return result.ToActionResult();
    }

    [HttpGet("{ticketId:guid}/activity")]
    public async Task<IActionResult> GetTicketActivity(Guid ticketId, CancellationToken cancellationToken)
    {
        var result = await sender.Send(new GetTicketActivityQuery(ticketId), cancellationToken);
        return result.ToActionResult();
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> DeleteTicket(Guid id, CancellationToken cancellationToken)
    {
        var result = await sender.Send(new DeleteTicketCommand(id), cancellationToken);
        return result.ToActionResult(NoContent);
    }
}

public record UpdateTicketRequest(
    Guid TeamId,
    TicketType? Type,
    TicketState? State,
    Guid? EpicId,
    string Title,
    string Body);

public record UpdateTicketStateRequest(TicketState? State);
