using AdessoWorldLeague.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AdessoWorldLeague.Infrastructure.Data.Configurations;

public class TeamConfiguration : IEntityTypeConfiguration<Team>
{
    public void Configure(EntityTypeBuilder<Team> builder)
    {
        builder.HasKey(t => t.Id);

        builder.Property(t => t.Name)
            .IsRequired()
            .HasMaxLength(100);

        builder.HasOne(t => t.Country)
            .WithMany(c => c.Teams)
            .HasForeignKey(t => t.CountryId)
            .OnDelete(DeleteBehavior.Restrict);

        // Seed Data
        builder.HasData(GetTeams());
    }

    private static List<Team> GetTeams()
    {
        var seedDate = new DateTime(2025, 1, 1, 0, 0, 0, DateTimeKind.Utc);

        var teams = new List<Team>
        {
            // Türkiye
            new() { Id = 1, Name = "Adesso İstanbul", CountryId = 1, CreatedAt = seedDate, CreatedBy = "System" },
            new() { Id = 2, Name = "Adesso Ankara", CountryId = 1, CreatedAt = seedDate, CreatedBy = "System" },
            new() { Id = 3, Name = "Adesso İzmir", CountryId = 1, CreatedAt = seedDate, CreatedBy = "System" },
            new() { Id = 4, Name = "Adesso Antalya", CountryId = 1, CreatedAt = seedDate, CreatedBy = "System" },

            // Almanya
            new() { Id = 5, Name = "Adesso Berlin", CountryId = 2, CreatedAt = seedDate, CreatedBy = "System" },
            new() { Id = 6, Name = "Adesso Frankfurt", CountryId = 2, CreatedAt = seedDate, CreatedBy = "System" },
            new() { Id = 7, Name = "Adesso Münih", CountryId = 2, CreatedAt = seedDate, CreatedBy = "System" },
            new() { Id = 8, Name = "Adesso Dortmund", CountryId = 2, CreatedAt = seedDate, CreatedBy = "System" },

            // Fransa
            new() { Id = 9, Name = "Adesso Paris", CountryId = 3, CreatedAt = seedDate, CreatedBy = "System" },
            new() { Id = 10, Name = "Adesso Marsilya", CountryId = 3, CreatedAt = seedDate, CreatedBy = "System" },
            new() { Id = 11, Name = "Adesso Nice", CountryId = 3, CreatedAt = seedDate, CreatedBy = "System" },
            new() { Id = 12, Name = "Adesso Lyon", CountryId = 3, CreatedAt = seedDate, CreatedBy = "System" },

            // Hollanda
            new() { Id = 13, Name = "Adesso Amsterdam", CountryId = 4, CreatedAt = seedDate, CreatedBy = "System" },
            new() { Id = 14, Name = "Adesso Rotterdam", CountryId = 4, CreatedAt = seedDate, CreatedBy = "System" },
            new() { Id = 15, Name = "Adesso Lahey", CountryId = 4, CreatedAt = seedDate, CreatedBy = "System" },
            new() { Id = 16, Name = "Adesso Eindhoven", CountryId = 4, CreatedAt = seedDate, CreatedBy = "System" },

            // Portekiz
            new() { Id = 17, Name = "Adesso Lisbon", CountryId = 5, CreatedAt = seedDate, CreatedBy = "System" },
            new() { Id = 18, Name = "Adesso Porto", CountryId = 5, CreatedAt = seedDate, CreatedBy = "System" },
            new() { Id = 19, Name = "Adesso Braga", CountryId = 5, CreatedAt = seedDate, CreatedBy = "System" },
            new() { Id = 20, Name = "Adesso Coimbra", CountryId = 5, CreatedAt = seedDate, CreatedBy = "System" },

            // İtalya
            new() { Id = 21, Name = "Adesso Roma", CountryId = 6, CreatedAt = seedDate, CreatedBy = "System" },
            new() { Id = 22, Name = "Adesso Milano", CountryId = 6, CreatedAt = seedDate, CreatedBy = "System" },
            new() { Id = 23, Name = "Adesso Venedik", CountryId = 6, CreatedAt = seedDate, CreatedBy = "System" },
            new() { Id = 24, Name = "Adesso Napoli", CountryId = 6, CreatedAt = seedDate, CreatedBy = "System" },

            // İspanya
            new() { Id = 25, Name = "Adesso Sevilla", CountryId = 7, CreatedAt = seedDate, CreatedBy = "System" },
            new() { Id = 26, Name = "Adesso Madrid", CountryId = 7, CreatedAt = seedDate, CreatedBy = "System" },
            new() { Id = 27, Name = "Adesso Barselona", CountryId = 7, CreatedAt = seedDate, CreatedBy = "System" },
            new() { Id = 28, Name = "Adesso Granada", CountryId = 7, CreatedAt = seedDate, CreatedBy = "System" },

            // Belçika
            new() { Id = 29, Name = "Adesso Brüksel", CountryId = 8, CreatedAt = seedDate, CreatedBy = "System" },
            new() { Id = 30, Name = "Adesso Brugge", CountryId = 8, CreatedAt = seedDate, CreatedBy = "System" },
            new() { Id = 31, Name = "Adesso Gent", CountryId = 8, CreatedAt = seedDate, CreatedBy = "System" },
            new() { Id = 32, Name = "Adesso Anvers", CountryId = 8, CreatedAt = seedDate, CreatedBy = "System" }
        };

        return teams;
    }
}

