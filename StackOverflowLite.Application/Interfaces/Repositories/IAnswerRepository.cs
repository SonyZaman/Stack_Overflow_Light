using StackOverflowLite.Domain.Entities;
namespace StackOverflowLite.Application.Interfaces.Repositories;
public interface IAnswerRepository
{
    Task<Answer?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<List<Answer>> GetByQuestionIdAsync(Guid questionId, CancellationToken cancellationToken = default);
    void Add(Answer answer);
    void Update(Answer answer);
    void Delete(Answer answer);
}
