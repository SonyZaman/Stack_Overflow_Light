using MediatR;
using StackOverflowLite.Application.Interfaces.Repositories;

namespace StackOverflowLite.Application.Features.Answers.UpdateAnswer;

public class UpdateAnswerHandler : IRequestHandler<UpdateAnswerCommand>
{
    private readonly IAnswerRepository _answerRepository;
    private readonly IUnitOfWork _unitOfWork;

    public UpdateAnswerHandler(IAnswerRepository answerRepository, IUnitOfWork unitOfWork)
    {
        _answerRepository = answerRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task Handle(UpdateAnswerCommand request, CancellationToken cancellationToken)
    {
        var answer = await _answerRepository.GetByIdAsync(request.Id, cancellationToken);
        if (answer == null) throw new Exception("Answer not found.");
        
        if (answer.AuthorId != request.UserId) throw new Exception("Only the author can update the answer.");

        answer.Content = request.Content;
        answer.UpdatedAt = DateTime.UtcNow;

        _answerRepository.Update(answer);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }
}
