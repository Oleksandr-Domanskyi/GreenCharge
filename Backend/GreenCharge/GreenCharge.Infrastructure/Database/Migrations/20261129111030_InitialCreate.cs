using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace GreenCharge.Infrastructure.Database.Migrations;

/// <inheritdoc />
public partial class InitialCreate : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "Chargers",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                Name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                Location = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Chargers", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "Reservations",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                ChargerId = table.Column<Guid>(type: "uuid", nullable: false),
                UserId = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                StartsAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                EndsAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Reservations", x => x.Id);
                table.CheckConstraint("CK_Reservations_EndsAfterStarts", "\"EndsAt\" > \"StartsAt\"");
                table.ForeignKey(
                    name: "FK_Reservations_Chargers_ChargerId",
                    column: x => x.ChargerId,
                    principalTable: "Chargers",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.InsertData(
            table: "Chargers",
            columns: new[] { "Id", "Location", "Name" },
            values: new object[,]
            {
                { new Guid("8f1c2a6e-1b5d-4c3a-9a1e-0d6f3b2c4a01"), "London", "King's Cross" },
                { new Guid("8f1c2a6e-1b5d-4c3a-9a1e-0d6f3b2c4a02"), "Manchester", "Piccadilly" },
                { new Guid("8f1c2a6e-1b5d-4c3a-9a1e-0d6f3b2c4a03"), "Edinburgh", "Waverley" }
            });

        migrationBuilder.CreateIndex(
            name: "IX_Chargers_Name",
            table: "Chargers",
            column: "Name",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_Reservations_ChargerId_StartsAt_EndsAt",
            table: "Reservations",
            columns: new[] { "ChargerId", "StartsAt", "EndsAt" });

        migrationBuilder.CreateIndex(
            name: "IX_Reservations_UserId",
            table: "Reservations",
            column: "UserId");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "Reservations");

        migrationBuilder.DropTable(
            name: "Chargers");
    }
}
