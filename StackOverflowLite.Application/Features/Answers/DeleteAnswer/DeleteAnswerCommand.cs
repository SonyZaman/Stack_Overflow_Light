using MediatR;

namespace StackOverflowLite.Application.Features.Answers.DeleteAnswer;

public record DeleteAnswerCommand(Guid Id, Guid UserId) : IRequest;
