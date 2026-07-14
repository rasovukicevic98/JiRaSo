using System.Security.Cryptography;
using JiRaso.Application.Abstractions;
using JiRaso.Application.Common;
using JiRaso.Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace JiRaso.Application.Auth.ResendVerification;

public class ResendVerificationCommandHandler(
    IAppDbContext dbContext,
    IEmailSender emailSender,
    IOptions<AppOptions> appOptions,
    ILogger<ResendVerificationCommandHandler> logger)
    : IRequestHandler<ResendVerificationCommand, Result>
{
    public async Task<Result> Handle(ResendVerificationCommand request, CancellationToken cancellationToken)
    {
        var email = request.Email.Trim().ToLowerInvariant();

        var user = await dbContext.Users
            .SingleOrDefaultAsync(u => u.Email == email, cancellationToken);

        // Do not reveal whether an account exists; silently succeed.
        if (user is null || user.EmailVerified)
        {
            return Result.Success();
        }

        var previousTokens = await dbContext.EmailVerificationTokens
            .Where(t => t.UserId == user.Id && !t.Used)
            .ToListAsync(cancellationToken);

        foreach (var previousToken in previousTokens)
        {
            previousToken.Used = true;
        }

        var verificationToken = new EmailVerificationToken
        {
            Id = Guid.NewGuid(),
            Token = Convert.ToHexString(RandomNumberGenerator.GetBytes(32)),
            UserId = user.Id,
            ExpiresAt = DateTime.UtcNow.AddHours(24),
            Used = false,
            CreatedAt = DateTime.UtcNow
        };

        dbContext.EmailVerificationTokens.Add(verificationToken);
        await dbContext.SaveChangesAsync(cancellationToken);

        var verificationLink =
            $"{appOptions.Value.FrontendBaseUrl.TrimEnd('/')}/verify-email?token={verificationToken.Token}";

        try
        {
            await emailSender.SendVerificationEmailAsync(user.Email, verificationLink, cancellationToken);
        }
        catch (Exception ex)
        {
            logger.LogWarning(ex, "Failed to send verification email to {Email}.", user.Email);
        }

        return Result.Success();
    }
}
