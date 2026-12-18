using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SavingsPortal.Api.Migrations;

/// <inheritdoc />
public partial class _20261218184349_AddFixedDeposits : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "FixedDeposits",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                FdNumber = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                CustomerId = table.Column<int>(type: "int", nullable: false),
                SavingsAccountId = table.Column<int>(type: "int", nullable: false),
                Principal = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                AnnualInterestRate = table.Column<decimal>(type: "decimal(5,2)", precision: 5, scale: 2, nullable: false),
                TenureMonths = table.Column<int>(type: "int", nullable: false),
                StartDate = table.Column<DateOnly>(type: "date", nullable: false),
                MaturityDate = table.Column<DateOnly>(type: "date", nullable: false),
                MaturityAmount = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                Status = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                ClosedOn = table.Column<DateOnly>(type: "date", nullable: true),
                PayoutAmount = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: true),
                PenaltyAmount = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: true),
                CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_FixedDeposits", x => x.Id);
                table.CheckConstraint("CK_FixedDeposits_Dates", "[MaturityDate] > [StartDate]");
                table.CheckConstraint("CK_FixedDeposits_Principal", "[Principal] > 0");
                table.CheckConstraint("CK_FixedDeposits_Tenure", "[TenureMonths] > 0");
                table.ForeignKey(
                    name: "FK_FixedDeposits_Customers_CustomerId",
                    column: x => x.CustomerId,
                    principalTable: "Customers",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_FixedDeposits_SavingsAccounts_SavingsAccountId",
                    column: x => x.SavingsAccountId,
                    principalTable: "SavingsAccounts",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateIndex(
            name: "IX_FixedDeposits_CustomerId",
            table: "FixedDeposits",
            column: "CustomerId");

        migrationBuilder.CreateIndex(
            name: "IX_FixedDeposits_FdNumber",
            table: "FixedDeposits",
            column: "FdNumber",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_FixedDeposits_SavingsAccountId",
            table: "FixedDeposits",
            column: "SavingsAccountId");

        migrationBuilder.CreateIndex(
            name: "IX_FixedDeposits_Status_MaturityDate",
            table: "FixedDeposits",
            columns: new[] { "Status", "MaturityDate" });
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "FixedDeposits");
    }
}
