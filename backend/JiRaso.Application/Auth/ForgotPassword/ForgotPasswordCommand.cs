using JiRaso.Application.Common;
using MediatR;

namespace JiRaso.Application.Auth.ForgotPassword;

public record ForgotPasswordCommand(string Email) : IRequest<Result>;
