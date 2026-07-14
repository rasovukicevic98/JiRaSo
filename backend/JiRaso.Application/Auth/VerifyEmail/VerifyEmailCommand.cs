using JiRaso.Application.Common;
using MediatR;

namespace JiRaso.Application.Auth.VerifyEmail;

public record VerifyEmailCommand(string Token) : IRequest<Result>;
