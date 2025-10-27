using AdessoWorldLeague.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AdessoWorldLeague.Infrastructure.Data.Configurations;

public class CountryConfiguration : IEntityTypeConfiguration<Country>
{
    public void Configure(EntityTypeBuilder<Country> builder)
    {
        builder.HasKey(c => c.Id);

        builder.Property(c => c.Name)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(c => c.Code)
            .IsRequired()
            .HasMaxLength(10);

        builder.HasMany(c => c.Teams)
            .WithOne(t => t.Country)
            .HasForeignKey(t => t.CountryId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasData(GetCountries());
    }

    private static List<Country> GetCountries()
    {
        var seedDate = new DateTime(2025, 1, 1, 0, 0, 0, DateTimeKind.Utc);
        var countries = new List<Country>
        {
            new() { Id = 1, Name = "Türkiye", Code = "TR", CreatedAt = seedDate, CreatedBy = "System" },
            new() { Id = 2, Name = "Almanya", Code = "DE", CreatedAt = seedDate, CreatedBy = "System" },
            new() { Id = 3, Name = "Fransa", Code = "FR", CreatedAt = seedDate, CreatedBy = "System" },
            new() { Id = 4, Name = "Hollanda", Code = "NL", CreatedAt = seedDate, CreatedBy = "System" },
            new() { Id = 5, Name = "Portekiz", Code = "PT", CreatedAt = seedDate, CreatedBy = "System" },
            new() { Id = 6, Name = "İtalya", Code = "IT", CreatedAt = seedDate, CreatedBy = "System" },
            new() { Id = 7, Name = "İspanya", Code = "ES", CreatedAt = seedDate, CreatedBy = "System" },
            new() { Id = 8, Name = "Belçika", Code = "BE", CreatedAt = seedDate, CreatedBy = "System" }
        };

        return countries;
    }
}

