using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace _2380602044_NguyenPhucHuuThanh_BTCN.Migrations
{
    /// <inheritdoc />
    public partial class ImproveStockDiscrepancyWorkflow : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Inventories_ProductId",
                table: "Inventories");

            migrationBuilder.AlterColumn<string>(
                name: "CountNo",
                table: "StockCounts",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AddColumn<string>(
                name: "CreatedByUserId",
                table: "StockCounts",
                type: "nvarchar(450)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedDate",
                table: "StockCounts",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<string>(
                name: "DifferenceReason",
                table: "StockCountDetails",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Reason",
                table: "StockAdjustments",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "AdjustmentNo",
                table: "StockAdjustments",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AddColumn<int>(
                name: "ActualQty",
                table: "StockAdjustments",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "ApprovedAt",
                table: "StockAdjustments",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ApprovedByUserId",
                table: "StockAdjustments",
                type: "nvarchar(450)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CreatedByUserId",
                table: "StockAdjustments",
                type: "nvarchar(450)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "RejectedAt",
                table: "StockAdjustments",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "RejectedByUserId",
                table: "StockAdjustments",
                type: "nvarchar(450)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "RejectedReason",
                table: "StockAdjustments",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<byte[]>(
                name: "RowVersion",
                table: "StockAdjustments",
                type: "rowversion",
                rowVersion: true,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Status",
                table: "StockAdjustments",
                type: "nvarchar(30)",
                maxLength: 30,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<int>(
                name: "StockCountDetailId",
                table: "StockAdjustments",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "StockCountId",
                table: "StockAdjustments",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "SystemQty",
                table: "StockAdjustments",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AlterColumn<string>(
                name: "TransactionType",
                table: "InventoryTransactions",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "ReferenceNo",
                table: "InventoryTransactions",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AddColumn<string>(
                name: "Note",
                table: "InventoryTransactions",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PerformedByUserId",
                table: "InventoryTransactions",
                type: "nvarchar(450)",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_StockCounts_CountNo",
                table: "StockCounts",
                column: "CountNo",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_StockCounts_CreatedByUserId",
                table: "StockCounts",
                column: "CreatedByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_StockAdjustments_AdjustmentNo",
                table: "StockAdjustments",
                column: "AdjustmentNo",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_StockAdjustments_ApprovedByUserId",
                table: "StockAdjustments",
                column: "ApprovedByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_StockAdjustments_CreatedByUserId",
                table: "StockAdjustments",
                column: "CreatedByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_StockAdjustments_RejectedByUserId",
                table: "StockAdjustments",
                column: "RejectedByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_StockAdjustments_StockCountDetailId",
                table: "StockAdjustments",
                column: "StockCountDetailId");

            migrationBuilder.CreateIndex(
                name: "IX_StockAdjustments_StockCountId",
                table: "StockAdjustments",
                column: "StockCountId");

            migrationBuilder.CreateIndex(
                name: "IX_InventoryTransactions_PerformedByUserId",
                table: "InventoryTransactions",
                column: "PerformedByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_Inventories_ProductId_WarehouseId_LocationId",
                table: "Inventories",
                columns: new[] { "ProductId", "WarehouseId", "LocationId" },
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_InventoryTransactions_AspNetUsers_PerformedByUserId",
                table: "InventoryTransactions",
                column: "PerformedByUserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_StockAdjustments_AspNetUsers_ApprovedByUserId",
                table: "StockAdjustments",
                column: "ApprovedByUserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_StockAdjustments_AspNetUsers_CreatedByUserId",
                table: "StockAdjustments",
                column: "CreatedByUserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_StockAdjustments_AspNetUsers_RejectedByUserId",
                table: "StockAdjustments",
                column: "RejectedByUserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_StockAdjustments_StockCountDetails_StockCountDetailId",
                table: "StockAdjustments",
                column: "StockCountDetailId",
                principalTable: "StockCountDetails",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_StockAdjustments_StockCounts_StockCountId",
                table: "StockAdjustments",
                column: "StockCountId",
                principalTable: "StockCounts",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_StockCounts_AspNetUsers_CreatedByUserId",
                table: "StockCounts",
                column: "CreatedByUserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_InventoryTransactions_AspNetUsers_PerformedByUserId",
                table: "InventoryTransactions");

            migrationBuilder.DropForeignKey(
                name: "FK_StockAdjustments_AspNetUsers_ApprovedByUserId",
                table: "StockAdjustments");

            migrationBuilder.DropForeignKey(
                name: "FK_StockAdjustments_AspNetUsers_CreatedByUserId",
                table: "StockAdjustments");

            migrationBuilder.DropForeignKey(
                name: "FK_StockAdjustments_AspNetUsers_RejectedByUserId",
                table: "StockAdjustments");

            migrationBuilder.DropForeignKey(
                name: "FK_StockAdjustments_StockCountDetails_StockCountDetailId",
                table: "StockAdjustments");

            migrationBuilder.DropForeignKey(
                name: "FK_StockAdjustments_StockCounts_StockCountId",
                table: "StockAdjustments");

            migrationBuilder.DropForeignKey(
                name: "FK_StockCounts_AspNetUsers_CreatedByUserId",
                table: "StockCounts");

            migrationBuilder.DropIndex(
                name: "IX_StockCounts_CountNo",
                table: "StockCounts");

            migrationBuilder.DropIndex(
                name: "IX_StockCounts_CreatedByUserId",
                table: "StockCounts");

            migrationBuilder.DropIndex(
                name: "IX_StockAdjustments_AdjustmentNo",
                table: "StockAdjustments");

            migrationBuilder.DropIndex(
                name: "IX_StockAdjustments_ApprovedByUserId",
                table: "StockAdjustments");

            migrationBuilder.DropIndex(
                name: "IX_StockAdjustments_CreatedByUserId",
                table: "StockAdjustments");

            migrationBuilder.DropIndex(
                name: "IX_StockAdjustments_RejectedByUserId",
                table: "StockAdjustments");

            migrationBuilder.DropIndex(
                name: "IX_StockAdjustments_StockCountDetailId",
                table: "StockAdjustments");

            migrationBuilder.DropIndex(
                name: "IX_StockAdjustments_StockCountId",
                table: "StockAdjustments");

            migrationBuilder.DropIndex(
                name: "IX_InventoryTransactions_PerformedByUserId",
                table: "InventoryTransactions");

            migrationBuilder.DropIndex(
                name: "IX_Inventories_ProductId_WarehouseId_LocationId",
                table: "Inventories");

            migrationBuilder.DropColumn(
                name: "CreatedByUserId",
                table: "StockCounts");

            migrationBuilder.DropColumn(
                name: "CreatedDate",
                table: "StockCounts");

            migrationBuilder.DropColumn(
                name: "DifferenceReason",
                table: "StockCountDetails");

            migrationBuilder.DropColumn(
                name: "ActualQty",
                table: "StockAdjustments");

            migrationBuilder.DropColumn(
                name: "ApprovedAt",
                table: "StockAdjustments");

            migrationBuilder.DropColumn(
                name: "ApprovedByUserId",
                table: "StockAdjustments");

            migrationBuilder.DropColumn(
                name: "CreatedByUserId",
                table: "StockAdjustments");

            migrationBuilder.DropColumn(
                name: "RejectedAt",
                table: "StockAdjustments");

            migrationBuilder.DropColumn(
                name: "RejectedByUserId",
                table: "StockAdjustments");

            migrationBuilder.DropColumn(
                name: "RejectedReason",
                table: "StockAdjustments");

            migrationBuilder.DropColumn(
                name: "RowVersion",
                table: "StockAdjustments");

            migrationBuilder.DropColumn(
                name: "Status",
                table: "StockAdjustments");

            migrationBuilder.DropColumn(
                name: "StockCountDetailId",
                table: "StockAdjustments");

            migrationBuilder.DropColumn(
                name: "StockCountId",
                table: "StockAdjustments");

            migrationBuilder.DropColumn(
                name: "SystemQty",
                table: "StockAdjustments");

            migrationBuilder.DropColumn(
                name: "Note",
                table: "InventoryTransactions");

            migrationBuilder.DropColumn(
                name: "PerformedByUserId",
                table: "InventoryTransactions");

            migrationBuilder.AlterColumn<string>(
                name: "CountNo",
                table: "StockCounts",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(50)",
                oldMaxLength: 50);

            migrationBuilder.AlterColumn<string>(
                name: "Reason",
                table: "StockAdjustments",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(500)",
                oldMaxLength: 500);

            migrationBuilder.AlterColumn<string>(
                name: "AdjustmentNo",
                table: "StockAdjustments",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(50)",
                oldMaxLength: 50);

            migrationBuilder.AlterColumn<string>(
                name: "TransactionType",
                table: "InventoryTransactions",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(50)",
                oldMaxLength: 50);

            migrationBuilder.AlterColumn<string>(
                name: "ReferenceNo",
                table: "InventoryTransactions",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(50)",
                oldMaxLength: 50);

            migrationBuilder.CreateIndex(
                name: "IX_Inventories_ProductId",
                table: "Inventories",
                column: "ProductId");
        }
    }
}
