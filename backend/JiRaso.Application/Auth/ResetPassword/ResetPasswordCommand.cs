using JiRaso.Application.Common;
using MediatR;

namespace JiRaso.Application.Auth.ResetPassword;

public record ResetPasswordCommand(string Token, string NewPassword) : IRequest<Result>;
