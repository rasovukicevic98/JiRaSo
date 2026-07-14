using System.Security.Claims;
using JiRaso.Application.Abstractions;

namespace JiRaso.Api.Services;

public class CurrentUser(IHttpContextAccessor httpContextAccessor) : ICurrentUser
{
    public Guid UserId
    {
        get
        {
            // JwtBearer with default MapInboundClaims maps "sub" to ClaimTypes.NameIdentifier;
            // the raw "sub" fallback covers a non-mapping configuration.
            var principal = httpContextAccessor.HttpContext?.User;
            var value = principal?.FindFirstValue(ClaimTypes.NameIdentifier)
                ?? principal?.FindFirstValue("sub");

            // The FallbackPolicy guarantees an authenticated user on every endpoint that
            // reaches a handler using ICurrentUser, so a missing claim is a server bug.
            return Guid.TryParse(value, out var userId)
                ? userId
                : throw new InvalidOperationException("Current user id claim is missing or invalid.");
        }
    }
}
