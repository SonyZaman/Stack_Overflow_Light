using MediatR;
using StackOverflowLite.Application.Interfaces.Repositories;

namespace StackOverflowLite.Application.Features.Answers.DeleteAnswer;

public class DeleteAnswerHandler : IRequestHandler<DeleteAnswerCommand>
{
    private readonly IAnswerRepository _answerRepository;
    private readonly IQuestionRepository _questionRepository;
    private readonly IUnitOfWork _unitOfWork;

    public DeleteAnswerHandler(IAnswerRepository answerRepository, IQuestionRepository questionRepository, IUnitOfWork unitOfWork)
    {
        _answerRepository = answerRepository;
        _questionRepository = questionRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task Handle(DeleteAnswerCommand request, CancellationToken cancellationToken)
    {
        var answer = await _answerRepository.GetByIdAsync(request.Id, cancellationToken);
        if (answer == null) throw new Exception("Answer not found.");
        
        if (answer.AuthorId != request.UserId) throw new Exception("Only the author can delete the answer.");

        // A deleted answer cannot be the accepted answer, check this
        var question = await _questionRepository.GetByIdAsync(answer.QuestionId, cancellationToken);
        if (question != null && question.AcceptedAnswerId == answer.Id)
        {
            throw new Exception("Cannot delete the accepted answer. Unmark it first.");
        }

        _answerRepository.Delete(answer);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }
}
