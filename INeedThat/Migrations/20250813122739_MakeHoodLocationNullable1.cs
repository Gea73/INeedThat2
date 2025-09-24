using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace INeedThat.Migrations
{
    /// <inheritdoc />
    public partial class MakeHoodLocationNullable1 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_CrewMembers_Hoods_LocationId",
                table: "CrewMembers");

            migrationBuilder.DropIndex(
                name: "IX_CrewMembers_LocationId",
                table: "CrewMembers");

            migrationBuilder.DropColumn(
                name: "LocationId",
                table: "CrewMembers");

            migrationBuilder.CreateIndex(
                name: "IX_CrewMembers_HoodLocationId",
                table: "CrewMembers",
                column: "HoodLocationId");

            migrationBuilder.AddForeignKey(
                name: "FK_CrewMembers_Hoods_HoodLocationId",
                table: "CrewMembers",
                column: "HoodLocationId",
                principalTable: "Hoods",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_CrewMembers_Hoods_HoodLocationId",
                table: "CrewMembers");

            migrationBuilder.DropIndex(
                name: "IX_CrewMembers_HoodLocationId",
                table: "CrewMembers");

            migrationBuilder.AddColumn<int>(
                name: "LocationId",
                table: "CrewMembers",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_CrewMembers_LocationId",
                table: "CrewMembers",
                column: "LocationId");

            migrationBuilder.AddForeignKey(
                name: "FK_CrewMembers_Hoods_LocationId",
                table: "CrewMembers",
                column: "LocationId",
                principalTable: "Hoods",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
