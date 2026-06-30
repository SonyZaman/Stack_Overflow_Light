using MediatR;

namespace StackOverflowLite.Application.Features.Auth.GetProfile;

public record GetProfileQuery(Guid UserId) : IRequest<UserProfileDto>;

public record UserProfileDto(Guid Id, string Username, string Email, int Reputation);
