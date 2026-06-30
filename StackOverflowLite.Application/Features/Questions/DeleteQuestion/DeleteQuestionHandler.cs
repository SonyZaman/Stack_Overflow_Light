using MediatR;
using StackOverflowLite.Application.Interfaces.Repositories;

namespace StackOverflowLite.Application.Features.Questions.DeleteQuestion;

public class DeleteQuestionHandler : IRequestHandler<DeleteQuestionCommand>
{
    private readonly IQuestionRepository _questionRepository;
    private readonly IUnitOfWork _unitOfWork;

    public DeleteQuestionHandler(IQuestionRepository questionRepository, IUnitOfWork unitOfWork)
    {
        _questionRepository = questionRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task Handle(DeleteQuestionCommand request, CancellationToken cancellationToken)
    {
        var question = await _questionRepository.GetByIdAsync(request.Id, cancellationToken);
        if (question == null) throw new Exception("Question not found.");
        
        if (question.AuthorId != request.UserId) throw new Exception("Only the author can delete the question.");

        _questionRepository.Delete(question);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }
}
