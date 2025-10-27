using AdessoWorldLeague.Domain.Entities;
using AdessoWorldLeague.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace AdessoWorldLeague.Infrastructure.Repositories;

public class TeamRepository : Repository<Team>
{
    public TeamRepository(ApplicationDbContext context) : base(context)
    {
    }

    public override async Task<List<Team>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Include(t => t.Country)
            .ToListAsync(cancellationToken);
    }
}

