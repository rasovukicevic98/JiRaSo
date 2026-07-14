using System.Security.Cryptography;
using JiRaso.Application.Abstractions;
using JiRaso.Application.Common;
using JiRaso.Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace JiRaso.Application.Auth.ForgotPassword;

public class ForgotPasswordCommandHandler(
    IAppDbContext dbContext,
    IEmailSender emailSender,
    IOptions<AppOptions> appOptions,
    ILogger<ForgotPasswordCommandHandler> logger)
    : IRequestHandler<ForgotPasswordCommand, Result>
{
    public async Task<Result> Handle(ForgotPasswordCommand request, CancellationToken cancellationToken)
    {
        var email = request.Email.Trim().ToLowerInvariant();

        var user = await dbContext.Users
            .SingleOrDefaultAsync(u => u.Email == email, cancellationToken);

        // Do not reveal whether an account exists; silently succeed.
        // A reset can be requested even for unverified accounts: resetting the password
        // does not verify the email, and login still requires a verified email.
        if (user is null)
        {
            return Result.Success();
        }

        var previousTokens = await dbContext.PasswordResetTokens
            .Where(t => t.UserId == user.Id && !t.Used)
            .ToListAsync(cancellationToken);

        foreach (var previousToken in previousTokens)
        {
            previousToken.Used = true;
        }

        var resetToken = new PasswordResetToken
        {
            Id = Guid.NewGuid(),
            Token = Convert.ToHexString(RandomNumberGenerator.GetBytes(32)),
            UserId = user.Id,
            ExpiresAt = DateTime.UtcNow.AddHours(1),
            Used = false,
            CreatedAt = DateTime.UtcNow
        };

        dbContext.PasswordResetTokens.Add(resetToken);
        await dbContext.SaveChangesAsync(cancellationToken);

        var resetLink =
            $"{appOptions.Value.FrontendBaseUrl.TrimEnd('/')}/reset-password?token={resetToken.Token}";

        try
        {
            await emailSender.SendPasswordResetEmailAsync(user.Email, resetLink, cancellationToken);
        }
        catch (Exception ex)
        {
            logger.LogWarning(ex, "Failed to send password reset email to {Email}.", user.Email);
        }

        return Result.Success();
    }
}
