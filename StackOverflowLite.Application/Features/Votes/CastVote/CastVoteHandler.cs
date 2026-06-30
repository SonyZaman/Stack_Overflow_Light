using MediatR;
using StackOverflowLite.Application.Interfaces.Repositories;
using StackOverflowLite.Domain.Entities;
using StackOverflowLite.Domain.Enums;

namespace StackOverflowLite.Application.Features.Votes.CastVote;

public class CastVoteHandler : IRequestHandler<CastVoteCommand>
{
    private readonly IVoteRepository _voteRepository;
    private readonly IQuestionRepository _questionRepository;
    private readonly IAnswerRepository _answerRepository;
    private readonly IUserRepository _userRepository;
    private readonly IUnitOfWork _unitOfWork;

    public CastVoteHandler(IVoteRepository voteRepository, IQuestionRepository questionRepository, IAnswerRepository answerRepository, IUserRepository userRepository, IUnitOfWork unitOfWork)
    {
        _voteRepository = voteRepository;
        _questionRepository = questionRepository;
        _answerRepository = answerRepository;
        _userRepository = userRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task Handle(CastVoteCommand request, CancellationToken cancellationToken)
    {
        Guid contentAuthorId = Guid.Empty;

        if (request.Type == VotableType.Question)
        {
            var q = await _questionRepository.GetByIdAsync(request.VotableId, cancellationToken);
            if (q == null) throw new Exception("Question not found.");
            contentAuthorId = q.AuthorId;
        }
        else
        {
            var a = await _answerRepository.GetByIdAsync(request.VotableId, cancellationToken);
            if (a == null) throw new Exception("Answer not found.");
            contentAuthorId = a.AuthorId;
        }

        if (contentAuthorId == request.UserId) throw new Exception("Cannot vote on your own content.");

        var contentAuthor = await _userRepository.GetByIdAsync(contentAuthorId, cancellationToken);
        if (contentAuthor == null) throw new Exception("Author not found.");

        var existingVote = await _voteRepository.GetUserVoteAsync(request.UserId, request.VotableId, request.Type, cancellationToken);

        if (existingVote != null)
        {
            if (existingVote.Value == request.Value)
            {
                // Unvote - reverse the points and delete vote
                ReversePoints(contentAuthor, request.Type, existingVote.Value);
                _voteRepository.Delete(existingVote);
            }
            else
            {
                // Change vote - reverse old points, apply new points
                ReversePoints(contentAuthor, request.Type, existingVote.Value);
                ApplyPoints(contentAuthor, request.Type, request.Value);
                existingVote.Value = request.Value;
                _voteRepository.Update(existingVote);
            }
        }
        else
        {
            // New vote
            ApplyPoints(contentAuthor, request.Type, request.Value);
            var vote = new Vote
            {
                Id = Guid.NewGuid(),
                UserId = request.UserId,
                VotableId = request.VotableId,
                VotableType = request.Type,
                Value = request.Value,
                CreatedAt = DateTime.UtcNow
            };
            _voteRepository.Add(vote);
        }

        _userRepository.Update(contentAuthor);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }

    private void ApplyPoints(User author, VotableType type, VoteValue value)
    {
        int change = 0;
        if (type == VotableType.Question && value == VoteValue.Upvote) change = 5;
        if (type == VotableType.Question && value == VoteValue.Downvote) change = -1;
        if (type == VotableType.Answer && value == VoteValue.Upvote) change = 10;
        if (type == VotableType.Answer && value == VoteValue.Downvote) change = -2;

        author.Reputation = Math.Max(0, author.Reputation + change);
    }

    private void ReversePoints(User author, VotableType type, VoteValue value)
    {
        int change = 0;
        if (type == VotableType.Question && value == VoteValue.Upvote) change = -5;
        if (type == VotableType.Question && value == VoteValue.Downvote) change = 1;
        if (type == VotableType.Answer && value == VoteValue.Upvote) change = -10;
        if (type == VotableType.Answer && value == VoteValue.Downvote) change = 2;

        author.Reputation = Math.Max(0, author.Reputation + change);
    }
}
