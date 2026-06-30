using MediatR;

namespace StackOverflowLite.Application.Features.Auth.RegisterUser;

public record RegisterUserCommand(string Email, string Username, string Password) : IRequest<string>;
