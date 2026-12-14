using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FluentSpool.Migrations;

/// <inheritdoc />
public partial class _20261214012108_mssqllocal_migration_20261214_0220 : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "FK_Spool_Nature_NatureId",
            table: "Spool");

        migrationBuilder.DropIndex(
            name: "IX_Spool_NatureId",
            table: "Spool");

        migrationBuilder.AlterColumn<int>(
            name: "NatureId",
            table: "Spool",
            type: "int",
            nullable: false,
            defaultValue: 0,
            oldClrType: typeof(int),
            oldType: "int",
            oldNullable: true);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AlterColumn<int>(
            name: "NatureId",
            table: "Spool",
            type: "int",
            nullable: true,
            oldClrType: typeof(int),
            oldType: "int");

        migrationBuilder.CreateIndex(
            name: "IX_Spool_NatureId",
            table: "Spool",
            column: "NatureId");

        migrationBuilder.AddForeignKey(
            name: "FK_Spool_Nature_NatureId",
            table: "Spool",
            column: "NatureId",
            principalTable: "Nature",
            principalColumn: "Id");
    }
}
