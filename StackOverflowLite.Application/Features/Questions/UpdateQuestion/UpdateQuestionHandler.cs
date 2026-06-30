using MediatR;
using StackOverflowLite.Application.Interfaces.Repositories;

namespace StackOverflowLite.Application.Features.Questions.UpdateQuestion;

public class UpdateQuestionHandler : IRequestHandler<UpdateQuestionCommand>
{
    private readonly IQuestionRepository _questionRepository;
    private readonly IUnitOfWork _unitOfWork;

    public UpdateQuestionHandler(IQuestionRepository questionRepository, IUnitOfWork unitOfWork)
    {
        _questionRepository = questionRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task Handle(UpdateQuestionCommand request, CancellationToken cancellationToken)
    {
        var question = await _questionRepository.GetByIdAsync(request.Id, cancellationToken);
        if (question == null) throw new Exception("Question not found.");
        
        if (question.AuthorId != request.UserId) throw new Exception("Only the author can update the question.");

        question.Title = request.Title;
        question.Description = request.Description;
        question.UpdatedAt = DateTime.UtcNow;

        _questionRepository.Update(question);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }
}
