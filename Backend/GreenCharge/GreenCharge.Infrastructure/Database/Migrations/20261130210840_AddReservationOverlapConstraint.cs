using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GreenCharge.Infrastructure.Database.Migrations;

// Lets the database itself reject overlapping reservations of one charger, so two requests
// sent at the same moment cannot both book the same time. EF Core cannot model exclusion
// constraints, hence raw SQL. btree_gist is needed to compare "ChargerId" inside a GiST index.
public partial class AddReservationOverlapConstraint : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql("CREATE EXTENSION IF NOT EXISTS btree_gist;");

        // '[)' makes the end exclusive: 10:00-12:00 and 12:00-14:00 do not overlap.
        migrationBuilder.Sql("""
            ALTER TABLE "Reservations"
            ADD CONSTRAINT "EX_Reservations_NoOverlap"
            EXCLUDE USING gist ("ChargerId" WITH =, tstzrange("StartsAt", "EndsAt", '[)') WITH &&);
            """);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql("""ALTER TABLE "Reservations" DROP CONSTRAINT "EX_Reservations_NoOverlap";""");
    }
}
