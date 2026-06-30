using MediatR;

namespace StackOverflowLite.Application.Features.Questions.DeleteQuestion;

public record DeleteQuestionCommand(Guid Id, Guid UserId) : IRequest;
