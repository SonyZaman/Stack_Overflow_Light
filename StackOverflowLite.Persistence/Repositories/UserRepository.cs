using Microsoft.EntityFrameworkCore;
using StackOverflowLite.Application.Interfaces.Repositories;
using StackOverflowLite.Domain.Entities;

namespace StackOverflowLite.Persistence.Repositories;

public class UserRepository : IUserRepository
{
    private readonly AppDbContext _context;

    public UserRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<User?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.Users.FirstOrDefaultAsync(u => u.Id == id, cancellationToken);
    }

    public void Update(User user) => _context.Users.Update(user);
}
