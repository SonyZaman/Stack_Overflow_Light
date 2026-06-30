using MediatR;
using StackOverflowLite.Domain.Enums;

namespace StackOverflowLite.Application.Features.Votes.CastVote;

public record CastVoteCommand(Guid VotableId, VotableType Type, VoteValue Value, Guid UserId) : IRequest;
