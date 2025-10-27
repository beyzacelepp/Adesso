using AdessoWorldLeague.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace AdessoWorldLeague.Infrastructure.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) 
        : base(options)
    {
    }

    public DbSet<Country> Countries => Set<Country>();
    public DbSet<Team> Teams => Set<Team>();
    public DbSet<Draw> Draws => Set<Draw>();
    public DbSet<Group> Groups => Set<Group>();
    public DbSet<GroupTeam> GroupTeams => Set<GroupTeam>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);
    }
}

