using JiRaso.Domain.Enums;

namespace JiRaso.Domain.Entities;

public class Ticket
{
    public Guid Id { get; set; }

    // Sequential, database-generated number backing the short "TCK-{Number}" key.
    public int Number { get; set; }

    public Guid TeamId { get; set; }
    public Team Team { get; set; } = null!;
    public TicketType Type { get; set; }
    public TicketState State { get; set; }
    public Guid? EpicId { get; set; }
    public Epic? Epic { get; set; }
    public string Title { get; set; } = null!;
    public string Body { get; set; } = null!;
    public DateTime CreatedAt { get; set; }
    public DateTime ModifiedAt { get; set; }
    public Guid CreatedByUserId { get; set; }
    public User CreatedByUser { get; set; } = null!;
}
