using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace INeedThat.Migrations
{
    /// <inheritdoc />
    public partial class InitClean : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Hoods",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Name = table.Column<string>(type: "text", nullable: false),
                    Value = table.Column<int>(type: "integer", nullable: false),
                    AdjTopId = table.Column<int>(type: "integer", nullable: true),
                    AdjBotId = table.Column<int>(type: "integer", nullable: true),
                    AdjRigId = table.Column<int>(type: "integer", nullable: true),
                    AdjLefId = table.Column<int>(type: "integer", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Hoods", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Hoods_Hoods_AdjBotId",
                        column: x => x.AdjBotId,
                        principalTable: "Hoods",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Hoods_Hoods_AdjLefId",
                        column: x => x.AdjLefId,
                        principalTable: "Hoods",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Hoods_Hoods_AdjRigId",
                        column: x => x.AdjRigId,
                        principalTable: "Hoods",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Hoods_Hoods_AdjTopId",
                        column: x => x.AdjTopId,
                        principalTable: "Hoods",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Players",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Human = table.Column<bool>(type: "boolean", nullable: false),
                    Name = table.Column<string>(type: "text", nullable: false),
                    Cash = table.Column<int>(type: "integer", nullable: false),
                    Respect = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Players", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Guns",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Name = table.Column<string>(type: "text", nullable: false),
                    Firepower = table.Column<int>(type: "integer", nullable: false),
                    OwnerId = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Guns", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Guns_Players_OwnerId",
                        column: x => x.OwnerId,
                        principalTable: "Players",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Vehicles",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Name = table.Column<string>(type: "text", nullable: false),
                    Seats = table.Column<int>(type: "integer", nullable: false),
                    Armor = table.Column<int>(type: "integer", nullable: false),
                    OwnerId = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Vehicles", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Vehicles_Players_OwnerId",
                        column: x => x.OwnerId,
                        principalTable: "Players",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "CrewMembers",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Name = table.Column<string>(type: "text", nullable: false),
                    Brutality = table.Column<int>(type: "integer", nullable: false),
                    Hustle = table.Column<int>(type: "integer", nullable: false),
                    Snoop = table.Column<int>(type: "integer", nullable: false),
                    Loyalty = table.Column<int>(type: "integer", nullable: false),
                    Heat = table.Column<int>(type: "integer", nullable: false),
                    Lieutenant = table.Column<bool>(type: "boolean", nullable: false),
                    Captain = table.Column<bool>(type: "boolean", nullable: false),
                    Status = table.Column<int>(type: "integer", nullable: false),
                    MonthsUnavailable = table.Column<int>(type: "integer", nullable: false),
                    AlreadyMovedThisTurn = table.Column<bool>(type: "boolean", nullable: false),
                    PlayerAffId = table.Column<int>(type: "integer", nullable: false),
                    AffId = table.Column<int>(type: "integer", nullable: false),
                    HoodLocationId = table.Column<int>(type: "integer", nullable: true),
                    LocationId = table.Column<int>(type: "integer", nullable: false),
                    GunEquipId = table.Column<int>(type: "integer", nullable: true),
                    VehicleId = table.Column<int>(type: "integer", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CrewMembers", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CrewMembers_Guns_GunEquipId",
                        column: x => x.GunEquipId,
                        principalTable: "Guns",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_CrewMembers_Hoods_LocationId",
                        column: x => x.LocationId,
                        principalTable: "Hoods",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_CrewMembers_Players_AffId",
                        column: x => x.AffId,
                        principalTable: "Players",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_CrewMembers_Vehicles_VehicleId",
                        column: x => x.VehicleId,
                        principalTable: "Vehicles",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_CrewMembers_AffId",
                table: "CrewMembers",
                column: "AffId");

            migrationBuilder.CreateIndex(
                name: "IX_CrewMembers_GunEquipId",
                table: "CrewMembers",
                column: "GunEquipId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_CrewMembers_LocationId",
                table: "CrewMembers",
                column: "LocationId");

            migrationBuilder.CreateIndex(
                name: "IX_CrewMembers_VehicleId",
                table: "CrewMembers",
                column: "VehicleId");

            migrationBuilder.CreateIndex(
                name: "IX_Guns_OwnerId",
                table: "Guns",
                column: "OwnerId");

            migrationBuilder.CreateIndex(
                name: "IX_Hoods_AdjBotId",
                table: "Hoods",
                column: "AdjBotId");

            migrationBuilder.CreateIndex(
                name: "IX_Hoods_AdjLefId",
                table: "Hoods",
                column: "AdjLefId");

            migrationBuilder.CreateIndex(
                name: "IX_Hoods_AdjRigId",
                table: "Hoods",
                column: "AdjRigId");

            migrationBuilder.CreateIndex(
                name: "IX_Hoods_AdjTopId",
                table: "Hoods",
                column: "AdjTopId");

            migrationBuilder.CreateIndex(
                name: "IX_Vehicles_OwnerId",
                table: "Vehicles",
                column: "OwnerId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "CrewMembers");

            migrationBuilder.DropTable(
                name: "Guns");

            migrationBuilder.DropTable(
                name: "Hoods");

            migrationBuilder.DropTable(
                name: "Vehicles");

            migrationBuilder.DropTable(
                name: "Players");
        }
    }
}
