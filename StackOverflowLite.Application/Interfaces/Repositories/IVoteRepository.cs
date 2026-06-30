using StackOverflowLite.Domain.Entities;
using StackOverflowLite.Domain.Enums;
namespace StackOverflowLite.Application.Interfaces.Repositories;
public interface IVoteRepository
{
    Task<Vote?> GetUserVoteAsync(Guid userId, Guid votableId, VotableType type, CancellationToken cancellationToken = default);
    void Add(Vote vote);
    void Update(Vote vote);
    void Delete(Vote vote);
}
