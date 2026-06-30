using MediatR;

namespace StackOverflowLite.Application.Features.Questions.CreateQuestion;

public record CreateQuestionCommand(string Title, string Description, List<string> Tags, Guid AuthorId) : IRequest<Guid>;
