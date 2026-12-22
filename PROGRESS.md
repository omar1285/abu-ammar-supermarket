# Abu Ammar Supermarket — Project Progress

**Last Updated:** 2026-12-22  
**Total XP:** 1,155 XP  
**Current Rank:** Cashier  
**Next Rank:** Section Supervisor at 1,500 XP  
**Current Level:** Level 4 — Database  
**Status:** Completed (including Level 4 Boss Fight)

---

## Level 1 — Customer Understanding and Requirements

**Status:** Completed ✅ (including Level 1 Boss Fight)

### Completed Milestones
- Completed the customer interview and documented the **eight operational problems** at Abu Ammar Supermarket.
- Approved the **MVP scope** and **deferred (out-of-scope) features** for the first release.
- Reviewed and approved [`docs/requirements.md`](docs/requirements.md) as the MVP requirements document.
- Completed the **Level 1 Boss Fight**: explained why the project should start with a small, essential MVP and defer mobile ordering and home delivery to later releases.

### Confirmed Technical Stack
- **Frontend:** Next.js + TypeScript
- **Backend:** ASP.NET Core Web API with C#
- **Database:** PostgreSQL + Entity Framework Core
- **Deployment Target:** Google Cloud Run

### Important Approved Decisions
- **Gross Profit Report** is included in the MVP.
- **Net Profit** and **expense management** are deferred to a later release.
- **Weighted Average Cost** is the initially approved inventory costing method.
- Technical concepts will be taught gradually according to the original learning roadmap (no skipping ahead).

---

## Level 3 — Design / System Design

**Status:** Completed ✅ (including Level 3 Boss Fight)

### XP & Rank Summary
- **Previous Total XP:** 655 XP
- **Level 3 XP Earned:** 260 XP
- **New Total XP:** 915 XP
- **Current Rank:** Cashier
- **Next Rank:** Section Supervisor (at 1500 XP)

### Completed Milestones
- Completed all **five Level 3 tasks**.
- Created [`docs/architecture.md`](docs/architecture.md) documenting the system design, confirmed technology stack, 11 provisionally agreed database tables, preliminary API endpoint contract, team responsibilities, roles/permissions, and business rules.
- Completed the **Level 3 Boss Fight**: explained why `SaleItems` stores the historical selling price and cost basis instead of relying on the current values in `Products`.

---

## Level 4 — Database

**Status:** Completed ✅ (including all six tasks and the Level 4 Boss Fight)

### XP & Rank Summary
- **Previous Total XP:** 915 XP
- **Level 4 XP Breakdown:**
  - Task 2: +30 XP
  - Task 3: +40 XP
  - Task 4: +50 XP
  - Task 5: +20 XP
  - Boss Fight: +100 XP
- **Level 4 XP Recorded:** 240 XP
- **New Total XP:** 1,155 XP
- **Current Rank:** Cashier
- **Next Rank:** Section Supervisor (at 1,500 XP)

### Completed Milestones
- Completed all **six Level 4 tasks** and the **Level 4 Boss Fight**.
- Created ASP.NET Core Web API backend foundation in `backend/AbuAmmar.Api` (`net11.0`, SDK `11.0.100`).
- Installed EF Core & Npgsql packages (`Npgsql.EntityFrameworkCore.PostgreSQL 11.0.0`, `Microsoft.EntityFrameworkCore.Design 11.0.0`, and `dotnet-ef 11.0.0`).
- Implemented **12 EF Core entities/tables** in `AppDbContext` with explicit Fluent API configurations, constraints, indexes, and `DeleteBehavior.Restrict`.
- Configured secure local Neon PostgreSQL connection via **.NET User Secrets** (`ConnectionStrings:DefaultConnection`, SSL required; no secrets in source control).
- Created and applied both migrations to Neon:
  - `20261220000947_InitialCreate`
  - `20261220003535_SeedInitialCatalog`
- Seeded **6 flat categories** and **20 synthetic demo products** (`DEMO-0001`–`DEMO-0020`) via `CatalogSeedData.cs` (`HasData`).
- Verified Neon database integrity: 12 app tables + `__EFMigrationsHistory`, 16 FKs (`ON DELETE RESTRICT`), 24 check constraints, 26 non-PK indexes, `0` invalid categories/duplicate barcodes/sanity errors, and no fake batches/movements/sales/users/payments.
- Verified PostgreSQL identity sequences read-only:
  - `Categories_Id_seq`: `MAX(Id) = 6`, next value = `7`
  - `Products_Id_seq`: `MAX(Id) = 20`, next value = `21`
- Verified `dotnet build --no-restore`: **0 warnings, 0 errors**.

### Approved Database Design Decisions
- **12 tables total:** Added `TestPayments` as the 12th table to keep test-mode online payments separate from `Sales`, invoices, stock deductions, and real revenue.
- **Single stock source of truth:** `InventoryBatches.QuantityRemaining` is the source of truth; `Products.Quantity` is `[NotMapped]` / computed (0 when no batches exist) and is not persisted in PostgreSQL.
- **Weighted Average Cost & snapshots:** `Products.PurchaseCost` (`numeric(18,4)`) holds current WAC; `InventoryBatches.UnitCost` (`numeric(18,4)`) holds actual delivery cost; `SaleItems.UnitCostBasis` (`numeric(18,4)`) and `SaleItems.UnitSellingPrice` (`numeric(18,2)`) preserve historical snapshots.
- **Explicit FKs on `StockMovements`:** Nullable `InventoryBatchId`, `SaleItemId`, and `SalesReturnItemId` (no polymorphic `ReferenceType`/`ReferenceId`).
- **Normalized returns:** `SalesReturnItems` links to `SaleItemId` without duplicating `ProductId`.
- **Precision & timestamps:** `numeric(18,3)` quantities, `numeric(18,2)` selling prices/totals/refunds, `numeric(18,4)` unit/WAC costs, UTC `timestamp with time zone` timestamps, `jsonb` for `AuditLogs.Details`.
- **Safety & uniqueness:** Nullable unique `Products.Barcode` (multiple `NULL`s allowed), sequential unique `Sales.InvoiceNumber` via `sale_invoice_number_seq`, and `DeleteBehavior.Restrict` on all foreign keys.

### Boss Fight Learning Outcome
- Completed the **Level 4 Boss Fight**: understood that renaming a column/property in an EF Core model without creating and applying a new migration causes a mismatch between the C# model and the PostgreSQL schema, breaking API queries.

---

## Next Step
- **Level 5 — First API** (following the original learning roadmap; start first feature branch & PR from Level 5 per Git policy).
