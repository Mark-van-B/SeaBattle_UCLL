using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PRG.EVA01.SeaBattle.Migrations
{
    /// <inheritdoc />
    public partial class DbInit : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "Tbl");

            migrationBuilder.CreateTable(
                name: "Game",
                schema: "Tbl",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PlayerName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    StartedPlayingOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    AttemptsRemaining = table.Column<int>(type: "int", nullable: false),
                    IsOngoing = table.Column<bool>(type: "bit", nullable: false),
                    BoardSize = table.Column<int>(type: "int", nullable: false),
                    AmountOfBoats = table.Column<int>(type: "int", nullable: false),
                    MaximumAttempts = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Game", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Location",
                schema: "Tbl",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Letter = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Number = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Location", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "GameLog",
                schema: "Tbl",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    GameId = table.Column<int>(type: "int", nullable: false),
                    PlayerName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    LocationLetter = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    LocationNumber = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Result = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GameLog", x => x.Id);
                    table.ForeignKey(
                        name: "FK_GameLog_Game_GameId",
                        column: x => x.GameId,
                        principalSchema: "Tbl",
                        principalTable: "Game",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Boat",
                schema: "Tbl",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    GameId = table.Column<int>(type: "int", nullable: false),
                    LocationId = table.Column<int>(type: "int", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Boat", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Boat_Game_GameId",
                        column: x => x.GameId,
                        principalSchema: "Tbl",
                        principalTable: "Game",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Boat_Location_LocationId",
                        column: x => x.LocationId,
                        principalSchema: "Tbl",
                        principalTable: "Location",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Boat_GameId",
                schema: "Tbl",
                table: "Boat",
                column: "GameId");

            migrationBuilder.CreateIndex(
                name: "IX_Boat_LocationId",
                schema: "Tbl",
                table: "Boat",
                column: "LocationId");

            migrationBuilder.CreateIndex(
                name: "IX_GameLog_GameId",
                schema: "Tbl",
                table: "GameLog",
                column: "GameId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Boat",
                schema: "Tbl");

            migrationBuilder.DropTable(
                name: "GameLog",
                schema: "Tbl");

            migrationBuilder.DropTable(
                name: "Location",
                schema: "Tbl");

            migrationBuilder.DropTable(
                name: "Game",
                schema: "Tbl");
        }
    }
}
