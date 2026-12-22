using AbuAmmar.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace AbuAmmar.Api.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Product> Products => Set<Product>();
    public DbSet<Supplier> Suppliers => Set<Supplier>();
    public DbSet<InventoryBatch> InventoryBatches => Set<InventoryBatch>();
    public DbSet<StockMovement> StockMovements => Set<StockMovement>();
    public DbSet<User> Users => Set<User>();
    public DbSet<Sale> Sales => Set<Sale>();
    public DbSet<SaleItem> SaleItems => Set<SaleItem>();
    public DbSet<SalesReturn> SalesReturns => Set<SalesReturn>();
    public DbSet<SalesReturnItem> SalesReturnItems => Set<SalesReturnItem>();
    public DbSet<AuditLog> AuditLogs => Set<AuditLog>();
    public DbSet<TestPayment> TestPayments => Set<TestPayment>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Sequence for sequential unique invoice numbers (gaps are acceptable).
        modelBuilder.HasSequence<int>("sale_invoice_number_seq")
            .StartsAt(1)
            .IncrementsBy(1);

        // Categories (flat, non-nested)
        modelBuilder.Entity<Category>(entity =>
        {
            entity.ToTable("Categories");
            entity.HasKey(c => c.Id);
            entity.Property(c => c.Id).UseIdentityByDefaultColumn();
            entity.Property(c => c.Name).IsRequired().HasMaxLength(150);
            entity.Property(c => c.IsActive).IsRequired().HasDefaultValue(true);

            entity.HasIndex(c => c.Name).IsUnique();
        });

        // Products
        modelBuilder.Entity<Product>(entity =>
        {
            entity.ToTable("Products", t =>
            {
                t.HasCheckConstraint("CK_Products_PurchaseCost_NonNegative", "\"PurchaseCost\" >= 0");
                t.HasCheckConstraint("CK_Products_SellingPrice_NonNegative", "\"SellingPrice\" >= 0");
                t.HasCheckConstraint("CK_Products_LowStockThreshold_NonNegative", "\"LowStockThreshold\" >= 0");
            });

            entity.HasKey(p => p.Id);
            entity.Property(p => p.Id).UseIdentityByDefaultColumn();
            entity.Property(p => p.Name).IsRequired().HasMaxLength(200);
            entity.Property(p => p.Barcode).HasMaxLength(100);
            entity.Property(p => p.PurchaseCost).HasPrecision(18, 4).IsRequired();
            entity.Property(p => p.SellingPrice).HasPrecision(18, 2).IsRequired();
            entity.Property(p => p.LowStockThreshold).HasPrecision(18, 3).IsRequired();
            entity.Property(p => p.IsActive).IsRequired().HasDefaultValue(true);
            entity.Property(p => p.CreatedAt).HasColumnType("timestamp with time zone").IsRequired();
            entity.Property(p => p.UpdatedAt).HasColumnType("timestamp with time zone").IsRequired();

            // Computed from InventoryBatches.QuantityRemaining — never persisted independently.
            entity.Ignore(p => p.Quantity);

            // Standard PostgreSQL unique index allows multiple NULL barcodes.
            entity.HasIndex(p => p.Barcode).IsUnique();
            entity.HasIndex(p => p.CategoryId);

            entity.HasOne(p => p.Category)
                .WithMany(c => c.Products)
                .HasForeignKey(p => p.CategoryId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // Suppliers
        modelBuilder.Entity<Supplier>(entity =>
        {
            entity.ToTable("Suppliers");
            entity.HasKey(s => s.Id);
            entity.Property(s => s.Id).UseIdentityByDefaultColumn();
            entity.Property(s => s.Name).IsRequired().HasMaxLength(200);
            entity.Property(s => s.Phone).HasMaxLength(50);
            entity.Property(s => s.ContactPerson).HasMaxLength(150);
            entity.Property(s => s.Address).HasMaxLength(300);
            entity.Property(s => s.Notes).HasMaxLength(1000);
            entity.Property(s => s.IsActive).IsRequired().HasDefaultValue(true);
        });

        // InventoryBatches
        modelBuilder.Entity<InventoryBatch>(entity =>
        {
            entity.ToTable("InventoryBatches", t =>
            {
                t.HasCheckConstraint("CK_InventoryBatches_QuantityReceived_Positive", "\"QuantityReceived\" > 0");
                t.HasCheckConstraint("CK_InventoryBatches_QuantityRemaining_Range", "\"QuantityRemaining\" >= 0 AND \"QuantityRemaining\" <= \"QuantityReceived\"");
                t.HasCheckConstraint("CK_InventoryBatches_UnitCost_NonNegative", "\"UnitCost\" >= 0");
            });

            entity.HasKey(b => b.Id);
            entity.Property(b => b.Id).UseIdentityByDefaultColumn();
            entity.Property(b => b.QuantityReceived).HasPrecision(18, 3).IsRequired();
            entity.Property(b => b.QuantityRemaining).HasPrecision(18, 3).IsRequired();
            entity.Property(b => b.UnitCost).HasPrecision(18, 4).IsRequired();
            entity.Property(b => b.ReceivedAt).HasColumnType("timestamp with time zone").IsRequired();
            entity.Property(b => b.ExpiryDate).HasColumnType("date");

            entity.HasIndex(b => new { b.ProductId, b.ExpiryDate });
            entity.HasIndex(b => b.SupplierId);

            entity.HasOne(b => b.Product)
                .WithMany(p => p.InventoryBatches)
                .HasForeignKey(b => b.ProductId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(b => b.Supplier)
                .WithMany(s => s.InventoryBatches)
                .HasForeignKey(b => b.SupplierId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // Users
        modelBuilder.Entity<User>(entity =>
        {
            entity.ToTable("Users", t =>
            {
                t.HasCheckConstraint("CK_Users_Role_Valid", "\"Role\" IN ('OwnerAdmin', 'Cashier')");
            });

            entity.HasKey(u => u.Id);
            entity.Property(u => u.Id).UseIdentityByDefaultColumn();
            entity.Property(u => u.Username).IsRequired().HasMaxLength(100);
            entity.Property(u => u.PasswordHash).IsRequired();
            entity.Property(u => u.Role).HasConversion<string>().HasMaxLength(30).IsRequired();
            entity.Property(u => u.IsActive).IsRequired().HasDefaultValue(true);
            entity.Property(u => u.CreatedAt).HasColumnType("timestamp with time zone").IsRequired();

            entity.HasIndex(u => u.Username).IsUnique();
        });

        // Sales
        modelBuilder.Entity<Sale>(entity =>
        {
            entity.ToTable("Sales", t =>
            {
                t.HasCheckConstraint("CK_Sales_PaymentMethod_Valid", "\"PaymentMethod\" IN ('Cash', 'ElectronicWallet')");
                t.HasCheckConstraint("CK_Sales_TotalAmount_NonNegative", "\"TotalAmount\" >= 0");
            });

            entity.HasKey(s => s.Id);
            entity.Property(s => s.Id).UseIdentityByDefaultColumn();
            entity.Property(s => s.InvoiceNumber)
                .HasDefaultValueSql("nextval('sale_invoice_number_seq')")
                .IsRequired();
            entity.Property(s => s.SaleDate).HasColumnType("timestamp with time zone").IsRequired();
            entity.Property(s => s.PaymentMethod).HasConversion<string>().HasMaxLength(30).IsRequired();
            entity.Property(s => s.TotalAmount).HasPrecision(18, 2).IsRequired();

            entity.HasIndex(s => s.InvoiceNumber).IsUnique();
            entity.HasIndex(s => s.SaleDate);
            entity.HasIndex(s => s.CashierId);

            entity.HasOne(s => s.Cashier)
                .WithMany(u => u.Sales)
                .HasForeignKey(s => s.CashierId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // SaleItems
        modelBuilder.Entity<SaleItem>(entity =>
        {
            entity.ToTable("SaleItems", t =>
            {
                t.HasCheckConstraint("CK_SaleItems_Quantity_Positive", "\"Quantity\" > 0");
                t.HasCheckConstraint("CK_SaleItems_UnitSellingPrice_NonNegative", "\"UnitSellingPrice\" >= 0");
                t.HasCheckConstraint("CK_SaleItems_UnitCostBasis_NonNegative", "\"UnitCostBasis\" >= 0");
            });

            entity.HasKey(si => si.Id);
            entity.Property(si => si.Id).UseIdentityByDefaultColumn();
            entity.Property(si => si.Quantity).HasPrecision(18, 3).IsRequired();
            entity.Property(si => si.UnitSellingPrice).HasPrecision(18, 2).IsRequired();
            entity.Property(si => si.UnitCostBasis).HasPrecision(18, 4).IsRequired();

            entity.HasIndex(si => si.SaleId);
            entity.HasIndex(si => si.ProductId);

            entity.HasOne(si => si.Sale)
                .WithMany(s => s.Items)
                .HasForeignKey(si => si.SaleId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(si => si.Product)
                .WithMany(p => p.SaleItems)
                .HasForeignKey(si => si.ProductId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // SalesReturns
        modelBuilder.Entity<SalesReturn>(entity =>
        {
            entity.ToTable("SalesReturns", t =>
            {
                t.HasCheckConstraint("CK_SalesReturns_RefundedAmount_NonNegative", "\"RefundedAmount\" >= 0");
            });

            entity.HasKey(r => r.Id);
            entity.Property(r => r.Id).UseIdentityByDefaultColumn();
            entity.Property(r => r.RefundedAmount).HasPrecision(18, 2).IsRequired();
            entity.Property(r => r.ReturnedAt).HasColumnType("timestamp with time zone").IsRequired();
            entity.Property(r => r.Reason).HasMaxLength(500);

            entity.HasIndex(r => r.SaleId);
            entity.HasIndex(r => r.ProcessedByUserId);

            entity.HasOne(r => r.Sale)
                .WithMany(s => s.Returns)
                .HasForeignKey(r => r.SaleId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(r => r.ProcessedByUser)
                .WithMany(u => u.ProcessedReturns)
                .HasForeignKey(r => r.ProcessedByUserId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // SalesReturnItems (no duplicate ProductId — derived via SaleItem)
        modelBuilder.Entity<SalesReturnItem>(entity =>
        {
            entity.ToTable("SalesReturnItems", t =>
            {
                t.HasCheckConstraint("CK_SalesReturnItems_Quantity_Positive", "\"Quantity\" > 0");
                t.HasCheckConstraint("CK_SalesReturnItems_Condition_Valid", "\"Condition\" IN ('Good', 'Damaged')");
                t.HasCheckConstraint("CK_SalesReturnItems_RefundAmount_NonNegative", "\"RefundAmount\" >= 0");
            });

            entity.HasKey(ri => ri.Id);
            entity.Property(ri => ri.Id).UseIdentityByDefaultColumn();
            entity.Property(ri => ri.Quantity).HasPrecision(18, 3).IsRequired();
            entity.Property(ri => ri.Condition).HasConversion<string>().HasMaxLength(20).IsRequired();
            entity.Property(ri => ri.RefundAmount).HasPrecision(18, 2).IsRequired();

            entity.HasIndex(ri => ri.SalesReturnId);
            entity.HasIndex(ri => ri.SaleItemId);

            entity.HasOne(ri => ri.SalesReturn)
                .WithMany(r => r.Items)
                .HasForeignKey(ri => ri.SalesReturnId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(ri => ri.SaleItem)
                .WithMany(si => si.ReturnItems)
                .HasForeignKey(ri => ri.SaleItemId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // StockMovements (explicit nullable FKs, no polymorphic reference columns)
        modelBuilder.Entity<StockMovement>(entity =>
        {
            entity.ToTable("StockMovements", t =>
            {
                t.HasCheckConstraint("CK_StockMovements_Type_Valid", "\"MovementType\" IN ('Incoming', 'Outgoing', 'Damaged', 'SaleDeduction', 'Return', 'Adjustment')");
                t.HasCheckConstraint("CK_StockMovements_Quantity_Positive", "\"Quantity\" > 0");
                t.HasCheckConstraint("CK_StockMovements_NoConflictingReferences", "NOT (\"SaleItemId\" IS NOT NULL AND \"SalesReturnItemId\" IS NOT NULL)");
                t.HasCheckConstraint("CK_StockMovements_DamagedRequiresReason", "\"MovementType\" <> 'Damaged' OR (\"Reason\" IS NOT NULL AND length(btrim(\"Reason\")) > 0)");
                t.HasCheckConstraint("CK_StockMovements_SaleDeductionLinksSaleItem", "\"MovementType\" <> 'SaleDeduction' OR \"SaleItemId\" IS NOT NULL");
                t.HasCheckConstraint("CK_StockMovements_ReturnLinksReturnItem", "\"MovementType\" <> 'Return' OR \"SalesReturnItemId\" IS NOT NULL");
            });

            entity.HasKey(m => m.Id);
            entity.Property(m => m.Id).UseIdentityByDefaultColumn();
            entity.Property(m => m.MovementType).HasConversion<string>().HasMaxLength(30).IsRequired();
            entity.Property(m => m.Quantity).HasPrecision(18, 3).IsRequired();
            entity.Property(m => m.Reason).HasMaxLength(500);
            entity.Property(m => m.CreatedAt).HasColumnType("timestamp with time zone").IsRequired();

            entity.HasIndex(m => m.ProductId);
            entity.HasIndex(m => m.InventoryBatchId);
            entity.HasIndex(m => m.SaleItemId);
            entity.HasIndex(m => m.SalesReturnItemId);
            entity.HasIndex(m => m.CreatedAt);

            entity.HasOne(m => m.Product)
                .WithMany(p => p.StockMovements)
                .HasForeignKey(m => m.ProductId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(m => m.InventoryBatch)
                .WithMany(b => b.StockMovements)
                .HasForeignKey(m => m.InventoryBatchId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(m => m.SaleItem)
                .WithMany(si => si.StockMovements)
                .HasForeignKey(m => m.SaleItemId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(m => m.SalesReturnItem)
                .WithMany(ri => ri.StockMovements)
                .HasForeignKey(m => m.SalesReturnItemId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(m => m.PerformedByUser)
                .WithMany(u => u.StockMovements)
                .HasForeignKey(m => m.PerformedByUserId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // AuditLogs
        modelBuilder.Entity<AuditLog>(entity =>
        {
            entity.ToTable("AuditLogs");
            entity.HasKey(a => a.Id);
            entity.Property(a => a.Id).UseIdentityByDefaultColumn();
            entity.Property(a => a.Action).IsRequired().HasMaxLength(100);
            entity.Property(a => a.EntityName).IsRequired().HasMaxLength(100);
            entity.Property(a => a.EntityId).HasMaxLength(100);
            entity.Property(a => a.Timestamp).HasColumnType("timestamp with time zone").IsRequired();
            entity.Property(a => a.Details).HasColumnType("jsonb");

            entity.HasIndex(a => a.UserId);
            entity.HasIndex(a => a.Timestamp);
            entity.HasIndex(a => new { a.EntityName, a.EntityId });

            entity.HasOne(a => a.User)
                .WithMany(u => u.AuditLogs)
                .HasForeignKey(a => a.UserId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // TestPayments (separate from Sales, invoices, and stock movements)
        modelBuilder.Entity<TestPayment>(entity =>
        {
            entity.ToTable("TestPayments", t =>
            {
                t.HasCheckConstraint("CK_TestPayments_Amount_NonNegative", "\"Amount\" >= 0");
                t.HasCheckConstraint("CK_TestPayments_Status_Valid", "\"Status\" IN ('Pending', 'Succeeded', 'Failed', 'Cancelled')");
            });

            entity.HasKey(tp => tp.Id);
            entity.Property(tp => tp.Id).UseIdentityByDefaultColumn();
            entity.Property(tp => tp.Provider).IsRequired().HasMaxLength(100);
            entity.Property(tp => tp.ExternalReference).HasMaxLength(200);
            entity.Property(tp => tp.Amount).HasPrecision(18, 2).IsRequired();
            entity.Property(tp => tp.Currency).IsRequired().HasMaxLength(3).HasDefaultValue("EGP");
            entity.Property(tp => tp.Status).HasConversion<string>().HasMaxLength(30).IsRequired();
            entity.Property(tp => tp.CreatedAt).HasColumnType("timestamp with time zone").IsRequired();
            entity.Property(tp => tp.UpdatedAt).HasColumnType("timestamp with time zone").IsRequired();

            entity.HasIndex(tp => tp.ExternalReference);
            entity.HasIndex(tp => tp.Status);
        });

        CatalogSeedData.Seed(modelBuilder);
    }
}
