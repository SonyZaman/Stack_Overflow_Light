using Microsoft.EntityFrameworkCore;
using StackOverflowLite.Application.Interfaces.Repositories;
using StackOverflowLite.Domain.Entities;
using StackOverflowLite.Domain.Enums;

namespace StackOverflowLite.Persistence.Repositories;

public class VoteRepository : IVoteRepository
{
    private readonly AppDbContext _context;

    public VoteRepository(AppDbContext context)
    {
        _context = context;
    }

    public void Add(Vote vote) => _context.Votes.Add(vote);

    public void Delete(Vote vote) => _context.Votes.Remove(vote);

    public async Task<Vote?> GetUserVoteAsync(Guid userId, Guid votableId, VotableType type, CancellationToken cancellationToken = default)
    {
        return await _context.Votes
            .FirstOrDefaultAsync(v => v.UserId == userId && v.VotableId == votableId && v.VotableType == type, cancellationToken);
    }

    public void Update(Vote vote) => _context.Votes.Update(vote);
}
