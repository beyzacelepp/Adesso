using AdessoWorldLeague.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AdessoWorldLeague.Infrastructure.Data.Configurations;

public class GroupConfiguration : IEntityTypeConfiguration<Group>
{
    public void Configure(EntityTypeBuilder<Group> builder)
    {
        builder.HasKey(g => g.Id);

        builder.Property(g => g.GroupName)
            .IsRequired()
            .HasMaxLength(1);

        builder.HasOne(g => g.Draw)
            .WithMany(d => d.Groups)
            .HasForeignKey(g => g.DrawId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(g => g.GroupTeams)
            .WithOne(gt => gt.Group)
            .HasForeignKey(gt => gt.GroupId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}

