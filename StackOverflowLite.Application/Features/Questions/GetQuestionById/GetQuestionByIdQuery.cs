using MediatR;

namespace StackOverflowLite.Application.Features.Questions.GetQuestionById;

public record GetQuestionByIdQuery(Guid Id) : IRequest<QuestionDetailDto>;

public record QuestionDetailDto(Guid Id, string Title, string Description, string AuthorUsername, int ViewsCount, List<string> Tags, Guid? AcceptedAnswerId, DateTime CreatedAt, List<AnswerDto> Answers);

public record AnswerDto(Guid Id, string Content, string AuthorUsername, bool IsAccepted, DateTime CreatedAt);
