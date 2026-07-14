using System.Text.Json;
using JiRaso.Domain.Entities;

namespace JiRaso.Application.Tickets.Common;

// Builds TicketActivity audit rows. Enum values are recorded in the same canonical
// snake_case form the API serializes ("bug", "in_progress", ...) so the frontend can
// render activity entries with the exact values it already knows.
public static class TicketActivityHelper
{
    public static string EnumValue<TEnum>(TEnum value) where TEnum : struct, Enum =>
        JsonNamingPolicy.SnakeCaseLower.ConvertName(value.ToString());

    public static TicketActivity Activity(
        Guid ticketId,
        Guid userId,
        string field,
        string? oldValue = null,
        string? newValue = null) =>
        new()
        {
            Id = Guid.NewGuid(),
            TicketId = ticketId,
            UserId = userId,
            Field = field,
            OldValue = oldValue,
            NewValue = newValue,
            CreatedAt = DateTime.UtcNow
        };
}
