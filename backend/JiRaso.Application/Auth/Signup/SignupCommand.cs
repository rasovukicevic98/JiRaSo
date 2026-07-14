using JiRaso.Application.Common;
using MediatR;

namespace JiRaso.Application.Auth.Signup;

public record SignupCommand(string Email, string Password) : IRequest<Result<SignupResponse>>;

public record SignupResponse(string Message);
