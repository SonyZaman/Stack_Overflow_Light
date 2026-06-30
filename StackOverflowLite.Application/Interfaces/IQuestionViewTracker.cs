namespace StackOverflowLite.Application.Interfaces;

public interface IQuestionViewTracker
{
    Task IncrementViewCountAsync(Guid questionId);
    Task<int> GetViewCountAsync(Guid questionId);
}
