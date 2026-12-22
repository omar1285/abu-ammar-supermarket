using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace AbuAmmar.Api.Migrations;

/// <inheritdoc />
public partial class _20261220000947_InitialCreate : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateSequence<int>(
            name: "sale_invoice_number_seq");

        migrationBuilder.CreateTable(
            name: "Categories",
            columns: table => new
            {
                Id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                Name = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                IsActive = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Categories", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "Suppliers",
            columns: table => new
            {
                Id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                Name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                Phone = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                ContactPerson = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: true),
                Address = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: true),
                Notes = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                IsActive = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Suppliers", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "TestPayments",
            columns: table => new
            {
                Id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                Provider = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                ExternalReference = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                Amount = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                Currency = table.Column<string>(type: "character varying(3)", maxLength: 3, nullable: false, defaultValue: "EGP"),
                Status = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                UpdatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_TestPayments", x => x.Id);
                table.CheckConstraint("CK_TestPayments_Amount_NonNegative", "\"Amount\" >= 0");
                table.CheckConstraint("CK_TestPayments_Status_Valid", "\"Status\" IN ('Pending', 'Succeeded', 'Failed', 'Cancelled')");
            });

        migrationBuilder.CreateTable(
            name: "Users",
            columns: table => new
            {
                Id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                Username = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                PasswordHash = table.Column<string>(type: "text", nullable: false),
                Role = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                IsActive = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Users", x => x.Id);
                table.CheckConstraint("CK_Users_Role_Valid", "\"Role\" IN ('OwnerAdmin', 'Cashier')");
            });

        migrationBuilder.CreateTable(
            name: "Products",
            columns: table => new
            {
                Id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                Name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                Barcode = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                CategoryId = table.Column<int>(type: "integer", nullable: false),
                PurchaseCost = table.Column<decimal>(type: "numeric(18,4)", precision: 18, scale: 4, nullable: false),
                SellingPrice = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                LowStockThreshold = table.Column<decimal>(type: "numeric(18,3)", precision: 18, scale: 3, nullable: false),
                IsActive = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                UpdatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Products", x => x.Id);
                table.CheckConstraint("CK_Products_LowStockThreshold_NonNegative", "\"LowStockThreshold\" >= 0");
                table.CheckConstraint("CK_Products_PurchaseCost_NonNegative", "\"PurchaseCost\" >= 0");
                table.CheckConstraint("CK_Products_SellingPrice_NonNegative", "\"SellingPrice\" >= 0");
                table.ForeignKey(
                    name: "FK_Products_Categories_CategoryId",
                    column: x => x.CategoryId,
                    principalTable: "Categories",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "AuditLogs",
            columns: table => new
            {
                Id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                UserId = table.Column<int>(type: "integer", nullable: true),
                Action = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                EntityName = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                EntityId = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                Timestamp = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                Details = table.Column<string>(type: "jsonb", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_AuditLogs", x => x.Id);
                table.ForeignKey(
                    name: "FK_AuditLogs_Users_UserId",
                    column: x => x.UserId,
                    principalTable: "Users",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "Sales",
            columns: table => new
            {
                Id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                InvoiceNumber = table.Column<int>(type: "integer", nullable: false, defaultValueSql: "nextval('sale_invoice_number_seq')"),
                SaleDate = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                PaymentMethod = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                TotalAmount = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                CashierId = table.Column<int>(type: "integer", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Sales", x => x.Id);
                table.CheckConstraint("CK_Sales_PaymentMethod_Valid", "\"PaymentMethod\" IN ('Cash', 'ElectronicWallet')");
                table.CheckConstraint("CK_Sales_TotalAmount_NonNegative", "\"TotalAmount\" >= 0");
                table.ForeignKey(
                    name: "FK_Sales_Users_CashierId",
                    column: x => x.CashierId,
                    principalTable: "Users",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "InventoryBatches",
            columns: table => new
            {
                Id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                ProductId = table.Column<int>(type: "integer", nullable: false),
                SupplierId = table.Column<int>(type: "integer", nullable: false),
                QuantityReceived = table.Column<decimal>(type: "numeric(18,3)", precision: 18, scale: 3, nullable: false),
                QuantityRemaining = table.Column<decimal>(type: "numeric(18,3)", precision: 18, scale: 3, nullable: false),
                UnitCost = table.Column<decimal>(type: "numeric(18,4)", precision: 18, scale: 4, nullable: false),
                ReceivedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                ExpiryDate = table.Column<DateOnly>(type: "date", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_InventoryBatches", x => x.Id);
                table.CheckConstraint("CK_InventoryBatches_QuantityReceived_Positive", "\"QuantityReceived\" > 0");
                table.CheckConstraint("CK_InventoryBatches_QuantityRemaining_Range", "\"QuantityRemaining\" >= 0 AND \"QuantityRemaining\" <= \"QuantityReceived\"");
                table.CheckConstraint("CK_InventoryBatches_UnitCost_NonNegative", "\"UnitCost\" >= 0");
                table.ForeignKey(
                    name: "FK_InventoryBatches_Products_ProductId",
                    column: x => x.ProductId,
                    principalTable: "Products",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_InventoryBatches_Suppliers_SupplierId",
                    column: x => x.SupplierId,
                    principalTable: "Suppliers",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "SaleItems",
            columns: table => new
            {
                Id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                SaleId = table.Column<int>(type: "integer", nullable: false),
                ProductId = table.Column<int>(type: "integer", nullable: false),
                Quantity = table.Column<decimal>(type: "numeric(18,3)", precision: 18, scale: 3, nullable: false),
                UnitSellingPrice = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                UnitCostBasis = table.Column<decimal>(type: "numeric(18,4)", precision: 18, scale: 4, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_SaleItems", x => x.Id);
                table.CheckConstraint("CK_SaleItems_Quantity_Positive", "\"Quantity\" > 0");
                table.CheckConstraint("CK_SaleItems_UnitCostBasis_NonNegative", "\"UnitCostBasis\" >= 0");
                table.CheckConstraint("CK_SaleItems_UnitSellingPrice_NonNegative", "\"UnitSellingPrice\" >= 0");
                table.ForeignKey(
                    name: "FK_SaleItems_Products_ProductId",
                    column: x => x.ProductId,
                    principalTable: "Products",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_SaleItems_Sales_SaleId",
                    column: x => x.SaleId,
                    principalTable: "Sales",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "SalesReturns",
            columns: table => new
            {
                Id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                SaleId = table.Column<int>(type: "integer", nullable: false),
                RefundedAmount = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                ProcessedByUserId = table.Column<int>(type: "integer", nullable: false),
                ReturnedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                Reason = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_SalesReturns", x => x.Id);
                table.CheckConstraint("CK_SalesReturns_RefundedAmount_NonNegative", "\"RefundedAmount\" >= 0");
                table.ForeignKey(
                    name: "FK_SalesReturns_Sales_SaleId",
                    column: x => x.SaleId,
                    principalTable: "Sales",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_SalesReturns_Users_ProcessedByUserId",
                    column: x => x.ProcessedByUserId,
                    principalTable: "Users",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "SalesReturnItems",
            columns: table => new
            {
                Id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                SalesReturnId = table.Column<int>(type: "integer", nullable: false),
                SaleItemId = table.Column<int>(type: "integer", nullable: false),
                Quantity = table.Column<decimal>(type: "numeric(18,3)", precision: 18, scale: 3, nullable: false),
                Condition = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                RefundAmount = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_SalesReturnItems", x => x.Id);
                table.CheckConstraint("CK_SalesReturnItems_Condition_Valid", "\"Condition\" IN ('Good', 'Damaged')");
                table.CheckConstraint("CK_SalesReturnItems_Quantity_Positive", "\"Quantity\" > 0");
                table.CheckConstraint("CK_SalesReturnItems_RefundAmount_NonNegative", "\"RefundAmount\" >= 0");
                table.ForeignKey(
                    name: "FK_SalesReturnItems_SaleItems_SaleItemId",
                    column: x => x.SaleItemId,
                    principalTable: "SaleItems",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_SalesReturnItems_SalesReturns_SalesReturnId",
                    column: x => x.SalesReturnId,
                    principalTable: "SalesReturns",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "StockMovements",
            columns: table => new
            {
                Id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                ProductId = table.Column<int>(type: "integer", nullable: false),
                InventoryBatchId = table.Column<int>(type: "integer", nullable: true),
                SaleItemId = table.Column<int>(type: "integer", nullable: true),
                SalesReturnItemId = table.Column<int>(type: "integer", nullable: true),
                MovementType = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                Quantity = table.Column<decimal>(type: "numeric(18,3)", precision: 18, scale: 3, nullable: false),
                Reason = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                PerformedByUserId = table.Column<int>(type: "integer", nullable: false),
                CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_StockMovements", x => x.Id);
                table.CheckConstraint("CK_StockMovements_DamagedRequiresReason", "\"MovementType\" <> 'Damaged' OR (\"Reason\" IS NOT NULL AND length(btrim(\"Reason\")) > 0)");
                table.CheckConstraint("CK_StockMovements_NoConflictingReferences", "NOT (\"SaleItemId\" IS NOT NULL AND \"SalesReturnItemId\" IS NOT NULL)");
                table.CheckConstraint("CK_StockMovements_Quantity_Positive", "\"Quantity\" > 0");
                table.CheckConstraint("CK_StockMovements_ReturnLinksReturnItem", "\"MovementType\" <> 'Return' OR \"SalesReturnItemId\" IS NOT NULL");
                table.CheckConstraint("CK_StockMovements_SaleDeductionLinksSaleItem", "\"MovementType\" <> 'SaleDeduction' OR \"SaleItemId\" IS NOT NULL");
                table.CheckConstraint("CK_StockMovements_Type_Valid", "\"MovementType\" IN ('Incoming', 'Outgoing', 'Damaged', 'SaleDeduction', 'Return', 'Adjustment')");
                table.ForeignKey(
                    name: "FK_StockMovements_InventoryBatches_InventoryBatchId",
                    column: x => x.InventoryBatchId,
                    principalTable: "InventoryBatches",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_StockMovements_Products_ProductId",
                    column: x => x.ProductId,
                    principalTable: "Products",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_StockMovements_SaleItems_SaleItemId",
                    column: x => x.SaleItemId,
                    principalTable: "SaleItems",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_StockMovements_SalesReturnItems_SalesReturnItemId",
                    column: x => x.SalesReturnItemId,
                    principalTable: "SalesReturnItems",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_StockMovements_Users_PerformedByUserId",
                    column: x => x.PerformedByUserId,
                    principalTable: "Users",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateIndex(
            name: "IX_AuditLogs_EntityName_EntityId",
            table: "AuditLogs",
            columns: new[] { "EntityName", "EntityId" });

        migrationBuilder.CreateIndex(
            name: "IX_AuditLogs_Timestamp",
            table: "AuditLogs",
            column: "Timestamp");

        migrationBuilder.CreateIndex(
            name: "IX_AuditLogs_UserId",
            table: "AuditLogs",
            column: "UserId");

        migrationBuilder.CreateIndex(
            name: "IX_Categories_Name",
            table: "Categories",
            column: "Name",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_InventoryBatches_ProductId_ExpiryDate",
            table: "InventoryBatches",
            columns: new[] { "ProductId", "ExpiryDate" });

        migrationBuilder.CreateIndex(
            name: "IX_InventoryBatches_SupplierId",
            table: "InventoryBatches",
            column: "SupplierId");

        migrationBuilder.CreateIndex(
            name: "IX_Products_Barcode",
            table: "Products",
            column: "Barcode",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_Products_CategoryId",
            table: "Products",
            column: "CategoryId");

        migrationBuilder.CreateIndex(
            name: "IX_SaleItems_ProductId",
            table: "SaleItems",
            column: "ProductId");

        migrationBuilder.CreateIndex(
            name: "IX_SaleItems_SaleId",
            table: "SaleItems",
            column: "SaleId");

        migrationBuilder.CreateIndex(
            name: "IX_Sales_CashierId",
            table: "Sales",
            column: "CashierId");

        migrationBuilder.CreateIndex(
            name: "IX_Sales_InvoiceNumber",
            table: "Sales",
            column: "InvoiceNumber",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_Sales_SaleDate",
            table: "Sales",
            column: "SaleDate");

        migrationBuilder.CreateIndex(
            name: "IX_SalesReturnItems_SaleItemId",
            table: "SalesReturnItems",
            column: "SaleItemId");

        migrationBuilder.CreateIndex(
            name: "IX_SalesReturnItems_SalesReturnId",
            table: "SalesReturnItems",
            column: "SalesReturnId");

        migrationBuilder.CreateIndex(
            name: "IX_SalesReturns_ProcessedByUserId",
            table: "SalesReturns",
            column: "ProcessedByUserId");

        migrationBuilder.CreateIndex(
            name: "IX_SalesReturns_SaleId",
            table: "SalesReturns",
            column: "SaleId");

        migrationBuilder.CreateIndex(
            name: "IX_StockMovements_CreatedAt",
            table: "StockMovements",
            column: "CreatedAt");

        migrationBuilder.CreateIndex(
            name: "IX_StockMovements_InventoryBatchId",
            table: "StockMovements",
            column: "InventoryBatchId");

        migrationBuilder.CreateIndex(
            name: "IX_StockMovements_PerformedByUserId",
            table: "StockMovements",
            column: "PerformedByUserId");

        migrationBuilder.CreateIndex(
            name: "IX_StockMovements_ProductId",
            table: "StockMovements",
            column: "ProductId");

        migrationBuilder.CreateIndex(
            name: "IX_StockMovements_SaleItemId",
            table: "StockMovements",
            column: "SaleItemId");

        migrationBuilder.CreateIndex(
            name: "IX_StockMovements_SalesReturnItemId",
            table: "StockMovements",
            column: "SalesReturnItemId");

        migrationBuilder.CreateIndex(
            name: "IX_TestPayments_ExternalReference",
            table: "TestPayments",
            column: "ExternalReference");

        migrationBuilder.CreateIndex(
            name: "IX_TestPayments_Status",
            table: "TestPayments",
            column: "Status");

        migrationBuilder.CreateIndex(
            name: "IX_Users_Username",
            table: "Users",
            column: "Username",
            unique: true);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "AuditLogs");

        migrationBuilder.DropTable(
            name: "StockMovements");

        migrationBuilder.DropTable(
            name: "TestPayments");

        migrationBuilder.DropTable(
            name: "InventoryBatches");

        migrationBuilder.DropTable(
            name: "SalesReturnItems");

        migrationBuilder.DropTable(
            name: "Suppliers");

        migrationBuilder.DropTable(
            name: "SaleItems");

        migrationBuilder.DropTable(
            name: "SalesReturns");

        migrationBuilder.DropTable(
            name: "Products");

        migrationBuilder.DropTable(
            name: "Sales");

        migrationBuilder.DropTable(
            name: "Categories");

        migrationBuilder.DropTable(
            name: "Users");

        migrationBuilder.DropSequence(
            name: "sale_invoice_number_seq");
    }
}
