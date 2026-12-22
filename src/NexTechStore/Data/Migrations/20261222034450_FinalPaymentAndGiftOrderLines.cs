using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NexTechStore.Data.Migrations
{
    /// <inheritdoc />
    public partial class FinalPaymentAndGiftOrderLines : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "PaidAt",
                table: "Orders",
                type: "TEXT",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PaymentBankCode",
                table: "Orders",
                type: "TEXT",
                maxLength: 30,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "PaymentStatus",
                table: "Orders",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "PaymentTransactionNo",
                table: "Orders",
                type: "TEXT",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PaymentTxnRef",
                table: "Orders",
                type: "TEXT",
                maxLength: 120,
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsGift",
                table: "OrderDetails",
                type: "INTEGER",
                nullable: false,
                defaultValue: false);

            migrationBuilder.CreateIndex(
                name: "IX_Orders_PaymentTxnRef",
                table: "Orders",
                column: "PaymentTxnRef");

            migrationBuilder.CreateIndex(
                name: "IX_Combos_Slug",
                table: "Combos",
                column: "Slug",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Orders_PaymentTxnRef",
                table: "Orders");

            migrationBuilder.DropIndex(
                name: "IX_Combos_Slug",
                table: "Combos");

            migrationBuilder.DropColumn(
                name: "PaidAt",
                table: "Orders");

            migrationBuilder.DropColumn(
                name: "PaymentBankCode",
                table: "Orders");

            migrationBuilder.DropColumn(
                name: "PaymentStatus",
                table: "Orders");

            migrationBuilder.DropColumn(
                name: "PaymentTransactionNo",
                table: "Orders");

            migrationBuilder.DropColumn(
                name: "PaymentTxnRef",
                table: "Orders");

            migrationBuilder.DropColumn(
                name: "IsGift",
                table: "OrderDetails");
        }
    }
}
