using JiRaso.Application.Abstractions;
using JiRaso.Application.Common;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace JiRaso.Application.Auth.VerifyEmail;

public class VerifyEmailCommandHandler(IAppDbContext dbContext)
    : IRequestHandler<VerifyEmailCommand, Result>
{
    public async Task<Result> Handle(VerifyEmailCommand request, CancellationToken cancellationToken)
    {
        var verificationToken = await dbContext.EmailVerificationTokens
            .Include(t => t.User)
            .SingleOrDefaultAsync(t => t.Token == request.Token, cancellationToken);

        if (verificationToken is null)
        {
            return Result.Failure(AuthErrors.TokenNotFound);
        }

        if (verificationToken.Used || verificationToken.User.EmailVerified)
        {
            return Result.Failure(AuthErrors.TokenAlreadyUsed);
        }

        if (verificationToken.ExpiresAt < DateTime.UtcNow)
        {
            return Result.Failure(AuthErrors.TokenExpired);
        }

        verificationToken.Used = true;
        verificationToken.User.EmailVerified = true;

        await dbContext.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}
