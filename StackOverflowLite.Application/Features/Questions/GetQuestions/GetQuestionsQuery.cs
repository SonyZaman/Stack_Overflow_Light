using MediatR;

namespace StackOverflowLite.Application.Features.Questions.GetQuestions;

public record GetQuestionsQuery(int Page = 1, int PageSize = 10, string? Tag = null) : IRequest<List<QuestionDto>>;

public record QuestionDto(Guid Id, string Title, string AuthorUsername, int ViewsCount, int AnswersCount, List<string> Tags, DateTime CreatedAt);
