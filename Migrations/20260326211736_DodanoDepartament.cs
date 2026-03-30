using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Wprawka1.Migrations
{
    /// <inheritdoc />
    public partial class DodanoDepartament : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "DepartamentId",
                table: "Pracownik",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateTable(
                name: "Departament",
                columns: table => new
                {
                    DepartamentId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nazwa = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: false),
                    Lokalizacja = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Departament", x => x.DepartamentId);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Pracownik_DepartamentId",
                table: "Pracownik",
                column: "DepartamentId");

            migrationBuilder.AddForeignKey(
                name: "FK_Pracownik_Departament_DepartamentId",
                table: "Pracownik",
                column: "DepartamentId",
                principalTable: "Departament",
                principalColumn: "DepartamentId",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Pracownik_Departament_DepartamentId",
                table: "Pracownik");

            migrationBuilder.DropTable(
                name: "Departament");

            migrationBuilder.DropIndex(
                name: "IX_Pracownik_DepartamentId",
                table: "Pracownik");

            migrationBuilder.DropColumn(
                name: "DepartamentId",
                table: "Pracownik");
        }
    }
}
