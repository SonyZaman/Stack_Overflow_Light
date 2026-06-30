using MediatR;
using StackOverflowLite.Application.Interfaces.Repositories;
using StackOverflowLite.Domain.Entities;

namespace StackOverflowLite.Application.Features.Answers.CreateAnswer;

public class CreateAnswerHandler : IRequestHandler<CreateAnswerCommand, Guid>
{
    private readonly IAnswerRepository _answerRepository;
    private readonly IQuestionRepository _questionRepository;
    private readonly IUnitOfWork _unitOfWork;

    public CreateAnswerHandler(IAnswerRepository answerRepository, IQuestionRepository questionRepository, IUnitOfWork unitOfWork)
    {
        _answerRepository = answerRepository;
        _questionRepository = questionRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Guid> Handle(CreateAnswerCommand request, CancellationToken cancellationToken)
    {
        var question = await _questionRepository.GetByIdAsync(request.QuestionId, cancellationToken);
        if (question == null) throw new Exception("Question not found.");

        var answer = new Answer
        {
            Id = Guid.NewGuid(),
            Content = request.Content,
            QuestionId = request.QuestionId,
            AuthorId = request.AuthorId,
            CreatedAt = DateTime.UtcNow
        };

        _answerRepository.Add(answer);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return answer.Id;
    }
}
