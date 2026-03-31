using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MarketPlace.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddReturnsSystem : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "TbCustomerWallets",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CustomerId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Balance = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TbCustomerWallets", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TbCustomerWallets_AspNetUsers_CustomerId",
                        column: x => x.CustomerId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "TbReturnRequests",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ReturnBarcode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    OrderId = table.Column<int>(type: "int", nullable: false),
                    CustomerId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    VendorId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    Reason = table.Column<int>(type: "int", nullable: false),
                    ReasonDetails = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    Images = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    VendorApproval = table.Column<bool>(type: "bit", nullable: true),
                    VendorNotes = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    VendorResponseAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    AdminApproval = table.Column<bool>(type: "bit", nullable: true),
                    AdminNotes = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    AdminId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    AdminResponseAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    PickupType = table.Column<int>(type: "int", nullable: true),
                    DeliveryAgentId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    ScheduledPickupDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    PickedUpAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ReceivedInWarehouseAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    InspectionPassed = table.Column<bool>(type: "bit", nullable: true),
                    InspectionNotes = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    InspectedById = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    InspectedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    RefundMethod = table.Column<int>(type: "int", nullable: true),
                    RefundAmount = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    ShippingDeduction = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    TotalRefund = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    RefundedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TbReturnRequests", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TbReturnRequests_AspNetUsers_AdminId",
                        column: x => x.AdminId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_TbReturnRequests_AspNetUsers_CustomerId",
                        column: x => x.CustomerId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_TbReturnRequests_AspNetUsers_DeliveryAgentId",
                        column: x => x.DeliveryAgentId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_TbReturnRequests_AspNetUsers_InspectedById",
                        column: x => x.InspectedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_TbReturnRequests_AspNetUsers_VendorId",
                        column: x => x.VendorId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_TbReturnRequests_TbOrders_OrderId",
                        column: x => x.OrderId,
                        principalTable: "TbOrders",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "TbWalletTransactions",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    WalletId = table.Column<int>(type: "int", nullable: false),
                    Type = table.Column<int>(type: "int", nullable: false),
                    Amount = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    BalanceBefore = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    BalanceAfter = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    ReferenceType = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    ReferenceId = table.Column<int>(type: "int", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TbWalletTransactions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TbWalletTransactions_TbCustomerWallets_WalletId",
                        column: x => x.WalletId,
                        principalTable: "TbCustomerWallets",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "TbReturnItems",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ReturnRequestId = table.Column<int>(type: "int", nullable: false),
                    OrderItemId = table.Column<int>(type: "int", nullable: false),
                    ProductId = table.Column<int>(type: "int", nullable: false),
                    ProductNameAr = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    ProductNameEn = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    ProductImage = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    VariantInfo = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    Quantity = table.Column<int>(type: "int", nullable: false),
                    OriginalQuantity = table.Column<int>(type: "int", nullable: false),
                    UnitPrice = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    Total = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    VendorId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ItemInspectionPassed = table.Column<bool>(type: "bit", nullable: true),
                    ItemInspectionNotes = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    ReturnedToStock = table.Column<bool>(type: "bit", nullable: false),
                    ReturnedToStockAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TbReturnItems", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TbReturnItems_AspNetUsers_VendorId",
                        column: x => x.VendorId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_TbReturnItems_TbOrderItems_OrderItemId",
                        column: x => x.OrderItemId,
                        principalTable: "TbOrderItems",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_TbReturnItems_TbReturnRequests_ReturnRequestId",
                        column: x => x.ReturnRequestId,
                        principalTable: "TbReturnRequests",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_TbCustomerWallets_CustomerId",
                table: "TbCustomerWallets",
                column: "CustomerId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_TbReturnItems_OrderItemId",
                table: "TbReturnItems",
                column: "OrderItemId");

            migrationBuilder.CreateIndex(
                name: "IX_TbReturnItems_ReturnRequestId",
                table: "TbReturnItems",
                column: "ReturnRequestId");

            migrationBuilder.CreateIndex(
                name: "IX_TbReturnItems_VendorId",
                table: "TbReturnItems",
                column: "VendorId");

            migrationBuilder.CreateIndex(
                name: "IX_TbReturnRequests_AdminId",
                table: "TbReturnRequests",
                column: "AdminId");

            migrationBuilder.CreateIndex(
                name: "IX_TbReturnRequests_CreatedAt",
                table: "TbReturnRequests",
                column: "CreatedAt");

            migrationBuilder.CreateIndex(
                name: "IX_TbReturnRequests_CustomerId",
                table: "TbReturnRequests",
                column: "CustomerId");

            migrationBuilder.CreateIndex(
                name: "IX_TbReturnRequests_DeliveryAgentId",
                table: "TbReturnRequests",
                column: "DeliveryAgentId");

            migrationBuilder.CreateIndex(
                name: "IX_TbReturnRequests_InspectedById",
                table: "TbReturnRequests",
                column: "InspectedById");

            migrationBuilder.CreateIndex(
                name: "IX_TbReturnRequests_OrderId",
                table: "TbReturnRequests",
                column: "OrderId");

            migrationBuilder.CreateIndex(
                name: "IX_TbReturnRequests_ReturnBarcode",
                table: "TbReturnRequests",
                column: "ReturnBarcode",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_TbReturnRequests_Status",
                table: "TbReturnRequests",
                column: "Status");

            migrationBuilder.CreateIndex(
                name: "IX_TbReturnRequests_VendorId",
                table: "TbReturnRequests",
                column: "VendorId");

            migrationBuilder.CreateIndex(
                name: "IX_TbWalletTransactions_CreatedAt",
                table: "TbWalletTransactions",
                column: "CreatedAt");

            migrationBuilder.CreateIndex(
                name: "IX_TbWalletTransactions_WalletId",
                table: "TbWalletTransactions",
                column: "WalletId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "TbReturnItems");

            migrationBuilder.DropTable(
                name: "TbWalletTransactions");

            migrationBuilder.DropTable(
                name: "TbReturnRequests");

            migrationBuilder.DropTable(
                name: "TbCustomerWallets");
        }
    }
}
