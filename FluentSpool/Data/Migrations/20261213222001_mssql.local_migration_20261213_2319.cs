using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FluentSpool.Migrations;

/// <inheritdoc />
public partial class _20261213222001_mssqllocal_migration_20261213_2319 : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "Nature",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                Name = table.Column<string>(type: "nvarchar(max)", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Nature", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "Spool",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                Name = table.Column<string>(type: "nvarchar(max)", nullable: true),
                Reference = table.Column<string>(type: "nvarchar(max)", nullable: true),
                OuterDiameter = table.Column<double>(type: "float", nullable: false),
                InnerDiameter = table.Column<double>(type: "float", nullable: false),
                CentralAxisDiameter = table.Column<double>(type: "float", nullable: false),
                OuterWidth = table.Column<double>(type: "float", nullable: false),
                InnerWidth = table.Column<double>(type: "float", nullable: false),
                Weight = table.Column<double>(type: "float", nullable: false),
                MaxWeight = table.Column<double>(type: "float", nullable: false),
                NatureId = table.Column<int>(type: "int", nullable: true),
                ApplicationUserId = table.Column<string>(type: "nvarchar(450)", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Spool", x => x.Id);
                table.ForeignKey(
                    name: "FK_Spool_AspNetUsers_ApplicationUserId",
                    column: x => x.ApplicationUserId,
                    principalTable: "AspNetUsers",
                    principalColumn: "Id");
                table.ForeignKey(
                    name: "FK_Spool_Nature_NatureId",
                    column: x => x.NatureId,
                    principalTable: "Nature",
                    principalColumn: "Id");
            });

        migrationBuilder.CreateIndex(
            name: "IX_Spool_ApplicationUserId",
            table: "Spool",
            column: "ApplicationUserId");

        migrationBuilder.CreateIndex(
            name: "IX_Spool_NatureId",
            table: "Spool",
            column: "NatureId");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "Spool");

        migrationBuilder.DropTable(
            name: "Nature");
    }
}
