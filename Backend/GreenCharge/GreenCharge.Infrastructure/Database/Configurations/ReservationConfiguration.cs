using GreenCharge.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GreenCharge.Infrastructure.Database.Configurations;

public class ReservationConfiguration : IEntityTypeConfiguration<Reservation>
{
    public void Configure(EntityTypeBuilder<Reservation> builder)
    {
        builder.ToTable(t => t.HasCheckConstraint(
            "CK_Reservations_EndsAfterStarts", "\"EndsAt\" > \"StartsAt\""));

        builder.HasKey(r => r.Id);

        builder.Property(r => r.UserId).HasMaxLength(64).IsRequired();

        builder.HasOne(r => r.Charger)
            .WithMany(c => c.Reservations)
            .HasForeignKey(r => r.ChargerId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(r => new { r.ChargerId, r.StartsAt, r.EndsAt });
        builder.HasIndex(r => r.UserId);
    }
}
