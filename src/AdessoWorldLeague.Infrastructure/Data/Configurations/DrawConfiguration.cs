using AdessoWorldLeague.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AdessoWorldLeague.Infrastructure.Data.Configurations;

public class DrawConfiguration : IEntityTypeConfiguration<Draw>
{
    public void Configure(EntityTypeBuilder<Draw> builder)
    {
        builder.HasKey(d => d.Id);

        builder.Property(d => d.DrawerFirstName)
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(d => d.DrawerLastName)
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(d => d.GroupCount)
            .IsRequired()
            .HasConversion<int>();

        builder.HasMany(d => d.Groups)
            .WithOne(g => g.Draw)
            .HasForeignKey(g => g.DrawId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}

