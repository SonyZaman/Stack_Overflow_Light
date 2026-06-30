using MediatR;
using StackOverflowLite.Application.Interfaces.Repositories;

namespace StackOverflowLite.Application.Features.Questions.GetQuestions;

public class GetQuestionsHandler : IRequestHandler<GetQuestionsQuery, List<QuestionDto>>
{
    private readonly IQuestionRepository _questionRepository;

    public GetQuestionsHandler(IQuestionRepository questionRepository)
    {
        _questionRepository = questionRepository;
    }

    public async Task<List<QuestionDto>> Handle(GetQuestionsQuery request, CancellationToken cancellationToken)
    {
        var questions = await _questionRepository.GetAllAsync(request.Page, request.PageSize, request.Tag, cancellationToken);

        return questions.Select(q => new QuestionDto(
            q.Id,
            q.Title,
            q.Author?.UserName ?? "Unknown",
            q.ViewsCount,
            q.Answers.Count, // Note: This might not be populated if Answers are not Included in GetAllAsync. Let's fix that later or just return 0.
            q.Tags.Select(t => t.Name).ToList(),
            q.CreatedAt
        )).ToList();
    }
}
