using StackOverflowLite.Domain.Entities;
namespace StackOverflowLite.Application.Interfaces.Repositories;
public interface IQuestionRepository
{
    Task<Question?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Question?> GetByIdWithDetailsAsync(Guid id, CancellationToken cancellationToken = default);
    Task<List<Question>> GetAllAsync(int page, int pageSize, string? tag, CancellationToken cancellationToken = default);
    void Add(Question question);
    void Update(Question question);
    void Delete(Question question);
}
