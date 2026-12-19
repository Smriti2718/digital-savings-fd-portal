using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SavingsPortal.Api.Migrations;

/// <inheritdoc />
public partial class _20261219101751_AddSavingsInterest : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<decimal>(
            name: "AccruedInterest",
            table: "SavingsAccounts",
            type: "decimal(18,4)",
            precision: 18,
            scale: 4,
            nullable: false,
            defaultValue: 0m);

        migrationBuilder.AddColumn<decimal>(
            name: "AnnualInterestRate",
            table: "SavingsAccounts",
            type: "decimal(5,2)",
            precision: 5,
            scale: 2,
            nullable: false,
            defaultValue: 0m);

        migrationBuilder.AddColumn<DateOnly>(
            name: "LastAccrualDate",
            table: "SavingsAccounts",
            type: "date",
            nullable: false,
            defaultValue: new DateOnly(1, 1, 1));

        migrationBuilder.AddColumn<DateOnly>(
            name: "LastInterestCreditDate",
            table: "SavingsAccounts",
            type: "date",
            nullable: false,
            defaultValue: new DateOnly(1, 1, 1));

        migrationBuilder.CreateTable(
            name: "InterestRunLogs",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                RunAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                AsOfDate = table.Column<DateOnly>(type: "date", nullable: false),
                TriggeredBy = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                AccountsAccrued = table.Column<int>(type: "int", nullable: false),
                InterestAccrued = table.Column<decimal>(type: "decimal(18,4)", precision: 18, scale: 4, nullable: false),
                AccountsCredited = table.Column<int>(type: "int", nullable: false),
                InterestCredited = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                FdsMatured = table.Column<int>(type: "int", nullable: false),
                FdPayout = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_InterestRunLogs", x => x.Id);
            });

        // EXEC: compiled only when it runs, so it also works in the generated db/schema.sql,
        // where the new columns are added in the same batch.
        migrationBuilder.Sql(
            "EXEC(N'UPDATE SavingsAccounts SET AnnualInterestRate = 3.50, " +
            "LastAccrualDate = OpenedOn, LastInterestCreditDate = OpenedOn')");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "InterestRunLogs");

        migrationBuilder.DropColumn(
            name: "AccruedInterest",
            table: "SavingsAccounts");

        migrationBuilder.DropColumn(
            name: "AnnualInterestRate",
            table: "SavingsAccounts");

        migrationBuilder.DropColumn(
            name: "LastAccrualDate",
            table: "SavingsAccounts");

        migrationBuilder.DropColumn(
            name: "LastInterestCreditDate",
            table: "SavingsAccounts");
    }
}
