using MediatR;

namespace StackOverflowLite.Application.Features.Answers.AcceptAnswer;

public record AcceptAnswerCommand(Guid QuestionId, Guid? AnswerId, Guid UserId) : IRequest;
