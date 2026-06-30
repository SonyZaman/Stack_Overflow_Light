using MediatR;
using StackOverflowLite.Application.Interfaces.Repositories;

namespace StackOverflowLite.Application.Features.Answers.AcceptAnswer;

public class AcceptAnswerHandler : IRequestHandler<AcceptAnswerCommand>
{
    private readonly IQuestionRepository _questionRepository;
    private readonly IAnswerRepository _answerRepository;
    private readonly IUserRepository _userRepository;
    private readonly IUnitOfWork _unitOfWork;

    public AcceptAnswerHandler(IQuestionRepository questionRepository, IAnswerRepository answerRepository, IUserRepository userRepository, IUnitOfWork unitOfWork)
    {
        _questionRepository = questionRepository;
        _answerRepository = answerRepository;
        _userRepository = userRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task Handle(AcceptAnswerCommand request, CancellationToken cancellationToken)
    {
        var question = await _questionRepository.GetByIdAsync(request.QuestionId, cancellationToken);
        if (question == null) throw new Exception("Question not found.");
        
        if (question.AuthorId != request.UserId) throw new Exception("Only the question author can accept an answer.");

        // If unmarking an answer
        if (request.AnswerId == null)
        {
            if (question.AcceptedAnswerId != null)
            {
                var prevAnswer = await _answerRepository.GetByIdAsync(question.AcceptedAnswerId.Value, cancellationToken);
                if (prevAnswer != null)
                {
                    var prevAuthor = await _userRepository.GetByIdAsync(prevAnswer.AuthorId, cancellationToken);
                    if (prevAuthor != null)
                    {
                        prevAuthor.Reputation = Math.Max(0, prevAuthor.Reputation - 15);
                        _userRepository.Update(prevAuthor);
                    }
                }
                question.AcceptedAnswerId = null;
            }
        }
        else
        {
            var answer = await _answerRepository.GetByIdAsync(request.AnswerId.Value, cancellationToken);
            if (answer == null || answer.QuestionId != request.QuestionId) throw new Exception("Invalid answer for this question.");
            if (answer.AuthorId == request.UserId) throw new Exception("Cannot accept your own answer.");

            // If switching from a previous answer, remove points from the previous author
            if (question.AcceptedAnswerId != null && question.AcceptedAnswerId != request.AnswerId)
            {
                var prevAnswer = await _answerRepository.GetByIdAsync(question.AcceptedAnswerId.Value, cancellationToken);
                if (prevAnswer != null)
                {
                    var prevAuthor = await _userRepository.GetByIdAsync(prevAnswer.AuthorId, cancellationToken);
                    if (prevAuthor != null)
                    {
                        prevAuthor.Reputation = Math.Max(0, prevAuthor.Reputation - 15);
                        _userRepository.Update(prevAuthor);
                    }
                }
            }

            // If it's a new acceptance (not just re-accepting the same one)
            if (question.AcceptedAnswerId != request.AnswerId)
            {
                var newAuthor = await _userRepository.GetByIdAsync(answer.AuthorId, cancellationToken);
                if (newAuthor != null)
                {
                    newAuthor.Reputation += 15;
                    _userRepository.Update(newAuthor);
                }
                
                question.AcceptedAnswerId = request.AnswerId;
            }
        }

        _questionRepository.Update(question);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }
}
