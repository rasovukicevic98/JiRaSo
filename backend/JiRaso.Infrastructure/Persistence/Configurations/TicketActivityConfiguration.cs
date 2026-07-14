using JiRaso.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace JiRaso.Infrastructure.Persistence.Configurations;

public class TicketActivityConfiguration : IEntityTypeConfiguration<TicketActivity>
{
    public void Configure(EntityTypeBuilder<TicketActivity> builder)
    {
        builder.HasKey(a => a.Id);

        builder.Property(a => a.Field)
            .IsRequired()
            .HasMaxLength(40);

        // Old/new values are plain nullable text (titles have no max length by spec).
        builder.Property(a => a.OldValue);
        builder.Property(a => a.NewValue);

        builder.Property(a => a.CreatedAt)
            .IsRequired();

        // Deleting a ticket cascade-deletes its activity trail (same as comments).
        builder.HasOne(a => a.Ticket)
            .WithMany()
            .HasForeignKey(a => a.TicketId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(a => a.User)
            .WithMany()
            .HasForeignKey(a => a.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(a => a.TicketId);
    }
}
