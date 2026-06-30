using MediatR;

namespace StackOverflowLite.Application.Features.Answers.CreateAnswer;

public record CreateAnswerCommand(string Content, Guid QuestionId, Guid AuthorId) : IRequest<Guid>;
