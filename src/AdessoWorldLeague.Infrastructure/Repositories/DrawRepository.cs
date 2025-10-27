using AdessoWorldLeague.Domain.Entities;
using AdessoWorldLeague.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace AdessoWorldLeague.Infrastructure.Repositories;

public class DrawRepository : Repository<Draw>
{
    public DrawRepository(ApplicationDbContext context) : base(context)
    {
    }

    public override async Task<Draw?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Include(d => d.Groups)
                .ThenInclude(g => g.GroupTeams)
                    .ThenInclude(gt => gt.Team)
                        .ThenInclude(t => t.Country)
            .FirstOrDefaultAsync(d => d.Id == id, cancellationToken);
    }

    public override async Task<List<Draw>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .OrderByDescending(d => d.CreatedAt)
            .ToListAsync(cancellationToken);
    }
}

