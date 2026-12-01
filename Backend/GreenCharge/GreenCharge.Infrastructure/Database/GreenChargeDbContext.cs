using GreenCharge.Core.Entities;
using Microsoft.EntityFrameworkCore;

namespace GreenCharge.Infrastructure.Database;

public class GreenChargeDbContext(DbContextOptions<GreenChargeDbContext> options) : DbContext(options)
{
    public DbSet<Charger> Chargers => Set<Charger>();
    public DbSet<Reservation> Reservations => Set<Reservation>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(GreenChargeDbContext).Assembly);
    }
}
