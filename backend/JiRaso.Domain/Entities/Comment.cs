namespace JiRaso.Domain.Entities;

public class Comment
{
    public Guid Id { get; set; }
    public Guid TicketId { get; set; }
    public Ticket Ticket { get; set; } = null!;
    public Guid AuthorUserId { get; set; }
    public User Author { get; set; } = null!;
    public string Body { get; set; } = null!;
    public DateTime CreatedAt { get; set; }

    // Null until the comment is edited; lets the UI show an "edited" marker.
    public DateTime? ModifiedAt { get; set; }
}
