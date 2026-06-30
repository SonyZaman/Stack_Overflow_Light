using MediatR;

namespace StackOverflowLite.Application.Features.Questions.UpdateQuestion;

public record UpdateQuestionCommand(Guid Id, string Title, string Description, Guid UserId) : IRequest;
