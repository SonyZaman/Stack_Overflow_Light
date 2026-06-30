using Microsoft.EntityFrameworkCore;
using StackOverflowLite.Application.Interfaces.Repositories;
using StackOverflowLite.Domain.Entities;

namespace StackOverflowLite.Persistence.Repositories;

public class TagRepository : ITagRepository
{
    private readonly AppDbContext _context;

    public TagRepository(AppDbContext context)
    {
        _context = context;
    }

    public void Add(Tag tag) => _context.Tags.Add(tag);

    public async Task<List<Tag>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _context.Tags
            .OrderBy(t => t.Name)
            .ToListAsync(cancellationToken);
    }

    public async Task<Tag?> GetByNameAsync(string name, CancellationToken cancellationToken = default)
    {
        return await _context.Tags.FirstOrDefaultAsync(t => t.Name.ToLower() == name.ToLower(), cancellationToken);
    }

    public async Task<List<Tag>> GetByNamesAsync(IEnumerable<string> names, CancellationToken cancellationToken = default)
    {
        var lowerNames = names.Select(n => n.ToLower()).ToList();
        return await _context.Tags.Where(t => lowerNames.Contains(t.Name.ToLower())).ToListAsync(cancellationToken);
    }
}
