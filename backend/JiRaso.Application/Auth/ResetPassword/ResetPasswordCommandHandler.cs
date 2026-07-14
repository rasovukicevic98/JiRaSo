using JiRaso.Application.Abstractions;
using JiRaso.Application.Common;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace JiRaso.Application.Auth.ResetPassword;

public class ResetPasswordCommandHandler(IAppDbContext dbContext, IPasswordHasher passwordHasher)
    : IRequestHandler<ResetPasswordCommand, Result>
{
    public async Task<Result> Handle(ResetPasswordCommand request, CancellationToken cancellationToken)
    {
        var resetToken = await dbContext.PasswordResetTokens
            .Include(t => t.User)
            .SingleOrDefaultAsync(t => t.Token == request.Token, cancellationToken);

        if (resetToken is null)
        {
            return Result.Failure(AuthErrors.ResetTokenNotFound);
        }

        if (resetToken.Used)
        {
            return Result.Failure(AuthErrors.ResetTokenAlreadyUsed);
        }

        if (resetToken.ExpiresAt < DateTime.UtcNow)
        {
            return Result.Failure(AuthErrors.ResetTokenExpired);
        }

        // Resetting the password intentionally does NOT verify the email;
        // login still requires a verified email.
        resetToken.User.PasswordHash = passwordHasher.Hash(request.NewPassword);
        resetToken.Used = true;

        await dbContext.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}
