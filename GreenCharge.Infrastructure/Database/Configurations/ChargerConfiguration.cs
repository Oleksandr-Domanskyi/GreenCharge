using GreenCharge.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GreenCharge.Infrastructure.Database.Configurations;

public class ChargerConfiguration : IEntityTypeConfiguration<Charger>
{
    public void Configure(EntityTypeBuilder<Charger> builder)
    {
        builder.HasKey(c => c.Id);

        builder.Property(c => c.Name).HasMaxLength(100).IsRequired();
        builder.HasIndex(c => c.Name).IsUnique();

        builder.Property(c => c.Location).HasMaxLength(200).IsRequired();

        builder.HasData(
            CreateCharger("8f1c2a6e-1b5d-4c3a-9a1e-0d6f3b2c4a01", "King's Cross", "London"),
            CreateCharger("8f1c2a6e-1b5d-4c3a-9a1e-0d6f3b2c4a02", "Piccadilly", "Manchester"),
            CreateCharger("8f1c2a6e-1b5d-4c3a-9a1e-0d6f3b2c4a03", "Waverley", "Edinburgh"));
    }

    private static Charger CreateCharger(string id, string name, string location) => new()
    {
        Id = Guid.Parse(id),
        Name = name,
        Location = location,
    };
}
