using JiRaso.Application.Common;
using MediatR;

namespace JiRaso.Application.Auth.ResendVerification;

public record ResendVerificationCommand(string Email) : IRequest<Result>;
