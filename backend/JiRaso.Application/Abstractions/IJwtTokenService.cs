using JiRaso.Domain.Entities;

namespace JiRaso.Application.Abstractions;

public interface IJwtTokenService
{
    (string Token, DateTime ExpiresAtUtc) CreateToken(User user);
}
