using MediatR;

namespace StackOverflowLite.Application.Features.Answers.UpdateAnswer;

public record UpdateAnswerCommand(Guid Id, string Content, Guid UserId) : IRequest;
