using JiRaso.Application.Common;
using MediatR;

namespace JiRaso.Application.Auth.Login;

public record LoginCommand(string Email, string Password) : IRequest<Result<LoginResponse>>;

public record LoginResponse(string AccessToken, DateTime ExpiresAtUtc);
