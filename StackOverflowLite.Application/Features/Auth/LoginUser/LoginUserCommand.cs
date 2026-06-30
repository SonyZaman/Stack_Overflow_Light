using MediatR;

namespace StackOverflowLite.Application.Features.Auth.LoginUser;

public record LoginUserCommand(string Email, string Password) : IRequest<string>;
