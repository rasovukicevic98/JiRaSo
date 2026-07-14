using JiRaso.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace JiRaso.Infrastructure.Persistence.Configurations;

public class CommentConfiguration : IEntityTypeConfiguration<Comment>
{
    public void Configure(EntityTypeBuilder<Comment> builder)
    {
        builder.HasKey(c => c.Id);

        // Spec forbids app-level max length on body: plain text column.
        builder.Property(c => c.Body)
            .IsRequired();

        builder.Property(c => c.CreatedAt)
            .IsRequired();

        // Null until the comment is edited.
        builder.Property(c => c.ModifiedAt);

        // Deleting a ticket cascade-deletes its comments (spec).
        builder.HasOne(c => c.Ticket)
            .WithMany()
            .HasForeignKey(c => c.TicketId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(c => c.Author)
            .WithMany()
            .HasForeignKey(c => c.AuthorUserId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(c => c.TicketId);
    }
}
