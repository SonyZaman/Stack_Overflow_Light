using MediatR;
using StackOverflowLite.Application.Interfaces;
using StackOverflowLite.Application.Interfaces.Repositories;

namespace StackOverflowLite.Application.Features.Questions.GetQuestionById;

public class GetQuestionByIdHandler : IRequestHandler<GetQuestionByIdQuery, QuestionDetailDto>
{
    private readonly IQuestionRepository _questionRepository;
    private readonly IQuestionViewTracker _viewTracker;

    public GetQuestionByIdHandler(IQuestionRepository questionRepository, IQuestionViewTracker viewTracker)
    {
        _questionRepository = questionRepository;
        _viewTracker = viewTracker;
    }

    public async Task<QuestionDetailDto> Handle(GetQuestionByIdQuery request, CancellationToken cancellationToken)
    {
        var question = await _questionRepository.GetByIdWithDetailsAsync(request.Id, cancellationToken);
        if (question == null) throw new Exception("Question not found.");

        await _viewTracker.IncrementViewCountAsync(question.Id);
        var views = await _viewTracker.GetViewCountAsync(question.Id);
        
        var answers = question.Answers.Select(a => new AnswerDto(
            a.Id,
            a.Content,
            a.Author?.UserName ?? "Unknown",
            question.AcceptedAnswerId == a.Id,
            a.CreatedAt
        )).ToList();

        return new QuestionDetailDto(
            question.Id,
            question.Title,
            question.Description,
            question.Author?.UserName ?? "Unknown",
            views,
            question.Tags.Select(t => t.Name).ToList(),
            question.AcceptedAnswerId,
            question.CreatedAt,
            answers
        );
    }
}
