using StackOverflowLite.Domain.Entities;
namespace StackOverflowLite.Application.Interfaces.Repositories;
public interface ITagRepository
{
    Task<Tag?> GetByNameAsync(string name, CancellationToken cancellationToken = default);
    Task<List<Tag>> GetByNamesAsync(IEnumerable<string> names, CancellationToken cancellationToken = default);
    Task<List<Tag>> GetAllAsync(CancellationToken cancellationToken = default);
    void Add(Tag tag);
}
