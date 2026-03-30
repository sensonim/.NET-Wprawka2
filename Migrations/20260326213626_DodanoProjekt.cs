using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Wprawka1.Migrations
{
    /// <inheritdoc />
    public partial class DodanoProjekt : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Projekt",
                columns: table => new
                {
                    ProjektId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nazwa = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Opis = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false),
                    Budzet = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    DataRozpoczecia = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DataZakonczenia = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Projekt", x => x.ProjektId);
                });

            migrationBuilder.CreateTable(
                name: "PracownikProjekt",
                columns: table => new
                {
                    PracownicyPracownikId = table.Column<int>(type: "int", nullable: false),
                    ProjektyProjektId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PracownikProjekt", x => new { x.PracownicyPracownikId, x.ProjektyProjektId });
                    table.ForeignKey(
                        name: "FK_PracownikProjekt_Pracownik_PracownicyPracownikId",
                        column: x => x.PracownicyPracownikId,
                        principalTable: "Pracownik",
                        principalColumn: "PracownikId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_PracownikProjekt_Projekt_ProjektyProjektId",
                        column: x => x.ProjektyProjektId,
                        principalTable: "Projekt",
                        principalColumn: "ProjektId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_PracownikProjekt_ProjektyProjektId",
                table: "PracownikProjekt",
                column: "ProjektyProjektId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "PracownikProjekt");

            migrationBuilder.DropTable(
                name: "Projekt");
        }
    }
}
