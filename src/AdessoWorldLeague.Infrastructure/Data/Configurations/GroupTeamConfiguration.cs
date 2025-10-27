using AdessoWorldLeague.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AdessoWorldLeague.Infrastructure.Data.Configurations;

public class GroupTeamConfiguration : IEntityTypeConfiguration<GroupTeam>
{
    public void Configure(EntityTypeBuilder<GroupTeam> builder)
    {
        builder.HasKey(gt => gt.Id);

        builder.HasOne(gt => gt.Group)
            .WithMany(g => g.GroupTeams)
            .HasForeignKey(gt => gt.GroupId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(gt => gt.Team)
            .WithMany(t => t.GroupTeams)
            .HasForeignKey(gt => gt.TeamId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}

