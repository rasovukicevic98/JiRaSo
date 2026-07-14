namespace JiRaso.Domain.Entities;

// Append-only audit trail for ticket changes. Field values:
// "created", "state", "type", "team", "epic", "title", "body".
public class TicketActivity
{
    public Guid Id { get; set; }
    public Guid TicketId { get; set; }
    public Ticket Ticket { get; set; } = null!;
    public Guid UserId { get; set; }
    public User User { get; set; } = null!;
    public string Field { get; set; } = null!;
    public string? OldValue { get; set; }
    public string? NewValue { get; set; }
    public DateTime CreatedAt { get; set; }
}
