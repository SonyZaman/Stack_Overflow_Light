using StackOverflowLite.Domain.Entities;
namespace StackOverflowLite.Application.Interfaces.Repositories;
public interface IUserRepository
{
    Task<User?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    void Update(User user);
}
