using System.Security.Cryptography;
using JiRaso.Application.Abstractions;
using JiRaso.Application.Common;
using JiRaso.Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace JiRaso.Application.Auth.Signup;

public class SignupCommandHandler(
    IAppDbContext dbContext,
    IPasswordHasher passwordHasher,
    IEmailSender emailSender,
    IOptions<AppOptions> appOptions,
    ILogger<SignupCommandHandler> logger)
    : IRequestHandler<SignupCommand, Result<SignupResponse>>
{
    public async Task<Result<SignupResponse>> Handle(SignupCommand request, CancellationToken cancellationToken)
    {
        var email = request.Email.Trim().ToLowerInvariant();

        var emailExists = await dbContext.Users.AnyAsync(u => u.Email == email, cancellationToken);
        if (emailExists)
        {
            return AuthErrors.DuplicateEmail;
        }

        var user = new User
        {
            Id = Guid.NewGuid(),
            Email = email,
            PasswordHash = passwordHasher.Hash(request.Password),
            EmailVerified = false,
            CreatedAt = DateTime.UtcNow
        };

        var verificationToken = new EmailVerificationToken
        {
            Id = Guid.NewGuid(),
            Token = Convert.ToHexString(RandomNumberGenerator.GetBytes(32)),
            UserId = user.Id,
            ExpiresAt = DateTime.UtcNow.AddHours(24),
            Used = false,
            CreatedAt = DateTime.UtcNow
        };

        dbContext.Users.Add(user);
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
            // Signup must not fail if email delivery fails; the user can request a resend.
            logger.LogWarning(ex, "Failed to send verification email to {Email}.", user.Email);
        }

        return new SignupResponse(
            "Account created. Please check your email to verify your account before logging in.");
    }
}
