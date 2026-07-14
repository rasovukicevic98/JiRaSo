using JiRaso.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace JiRaso.Application.Abstractions;

public interface IAppDbContext
{
    DbSet<User> Users { get; }
    DbSet<EmailVerificationToken> EmailVerificationTokens { get; }
    DbSet<PasswordResetToken> PasswordResetTokens { get; }
    DbSet<Team> Teams { get; }
    DbSet<Epic> Epics { get; }
    DbSet<Ticket> Tickets { get; }
    DbSet<Comment> Comments { get; }
    DbSet<TicketActivity> TicketActivities { get; }
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
