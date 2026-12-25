# Abu Ammar Supermarket — Project Progress

**Last Updated:** 2026-12-25  
**Total XP:** 1,745 XP  
**Current Rank:** Section Supervisor (مشرف قسم)  
**Next Rank:** Branch Manager (مدير فرع) at 2,500 XP  
**Current Level:** Level 6 — Frontend  
**Status:** Completed (including Level 6 Boss Fight, PR #2, and Code Learning Review)

---

## Active Coaching & Working Rules
- **Proactive Engineering Suggestions:** Keep `index.html` as the roadmap backbone, without limiting learning strictly to its checklist. Whenever a real-world engineering concept, Backend/.NET pattern, gap, or valuable extra skill fits the current stage and the learner's background (whether essential or genuinely beneficial), proactively suggest it with a clear explanation of its value and wait for approval before applying it.
- **Learning & Communication Style:** One task at a time; build the core concept before terminology; explain real code clearly in natural Egyptian Arabic using exact English technical terms (no Arabic transliteration); always plan and wait for explicit approval before editing files or running Git write/push operations.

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

## Level 5 — First API

**Status:** Completed ✅ (including all five tasks, Level 5 Boss Fight, and Code Learning Review)

### XP & Rank Summary
- **Previous Total XP:** 1,155 XP
- **Level 5 XP Breakdown:**
  - Task 1 (`server`, `port`, `localhost`, port conflict): +30 XP
  - Task 2 (First branch `feature/products-api`): +30 XP
  - Task 3 (Categories & Products CRUD API + DTOs + Validation + line-by-line controller reading): +50 XP
  - Task 4 (Swagger UI + HTTP Status Codes `200`, `201`, `204`, `400`, `404`, `409`): +40 XP
  - Task 5 (First Pull Request `#1`, review, merge into `main`, branch cleanup): +50 XP
  - Boss Fight: +100 XP
- **Level 5 XP Earned:** 300 XP
- **New Total XP:** 1,455 XP
- **Current Rank:** Cashier
- **Next Rank:** Section Supervisor (at 1,500 XP — 45 XP remaining)

### Completed Milestones
- Ran backend locally on `http://localhost:5009`, verified `200 OK` JSON response, observed real port conflict (`address already in use`), and verified port/PID inspection with `Get-NetTCPConnection`.
- Created first feature branch `feature/products-api` per Level 5+ Git policy.
- Implemented **10 CRUD endpoints** in `CategoriesController.cs` and `ProductsController.cs` with `CategoryDtos.cs` and `ProductDtos.cs`, validation, Soft Delete (`IsActive = false`), computed `Quantity` from `InventoryBatches`, and removed `WeatherForecast` template files.
- Installed `Swashbuckle.AspNetCore.SwaggerUI` `11.0.1`, enabled Swagger UI in `Development` (`/swagger`), and tested live endpoints & status codes against Neon.
- Opened, reviewed, and merged **Pull Request `#1`** into `main` (`8f43172`, commit `c78d87c`), pulled `main`, and deleted `feature/products-api`.
- Verified `dotnet build --no-restore` passed with **0 Warning(s), 0 Error(s)**.

### Approved Decisions in Level 5
- **Soft Delete:** `DELETE` sets `IsActive = false` on Categories and Products to protect historical data.
- **Direct `AppDbContext` in Controllers:** Kept simple in Level 5 (`Services` layer deferred to Level 7).
- **Computed stock only:** `Products.Quantity` is excluded from input DTOs and calculated from `InventoryBatches.QuantityRemaining`.
- **Nullable barcode normalization:** Blank/whitespace barcodes are normalized to `null` for PostgreSQL nullable unique index compatibility.
- **Development-only Swagger UI:** Enabled inside `if (app.Environment.IsDevelopment())`.

### Boss Fight Learning Outcome
- Understood the **3-layer defense** against invalid input (e.g., negative selling price): Frontend for UX only, Backend (`DTO Validation` + `Controller`) as the mandatory gatekeeper (`400 Bad Request`), and PostgreSQL `Check Constraints` as the final safety net.

### Code Learning Review (Completed ✅)
- **Files reviewed:** `CategoriesController.cs`, `ProductsController.cs`, `ProductDtos.cs`, `Program.cs`.
- **Concepts covered:** `API` vs `Controller` vs `Endpoint`, `DTO` vs `Entity` & Mapping, `[ApiController]`/`[Route]`/Dependency Injection, 2-step validation (DTO shape validation + DB existence/uniqueness checks before saving), EF Core (`AsNoTracking`, dynamic `Where` + `EF.Functions.ILike`, single-query `.Select` projection with `InventoryBatches.Sum`), Soft Delete, and Development-only Swagger UI.

---

## Level 6 — Frontend

**Status:** Completed ✅ (including all five tasks, Level 6 Boss Fight, PR #2, and Code Learning Review)

### XP & Rank Summary
- **Previous Total XP:** 1,455 XP
- **Level 6 XP Breakdown:**
  - Task 1 (`Node.js`, `npm`, `package.json`, `scripts`): +30 XP
  - Task 2 (Create Next.js + TypeScript + Tailwind CSS app and run on port `3000`): +30 XP
  - Task 3 (Products page fetching live data from Backend API): +50 XP
  - Task 4 (Encounter, understand, and resolve `CORS` in Backend): +40 XP
  - Task 5 (Add Product form + Frontend vs. Backend validation): +40 XP
  - Boss Fight (Port `3000` conflict between Backend and Frontend): +100 XP
- **Level 6 XP Earned:** 290 XP
- **New Total XP:** 1,745 XP
- **Current Rank:** Section Supervisor (مشرف قسم)
- **Next Rank:** Branch Manager (مدير فرع) at 2,500 XP

### Completed Milestones
- Verified local Node.js (`v26.15.1`) and npm (`11.21.3`, invoked via `npm.cmd` on Windows PowerShell due to `npm.ps1` execution policy).
- Created Arabic RTL Next.js (`16.5.3`) + React (`19.3.1`) + TypeScript (`^5`) + Tailwind CSS (`4.3.3`) application inside `frontend/` using App Router and offline-safe system Arabic fonts.
- Fixed browser-extension hydration mismatch warning (`TotalExt-Lang-en`) by adding `suppressHydrationWarning` on `<body>` in `frontend/src/app/layout.tsx`.
- Built `frontend/src/types/catalog.ts`, `frontend/src/lib/api.ts`, and `frontend/src/app/products/page.tsx` displaying live Neon products and categories from `http://localhost:5009`.
- Observed the real browser `CORS` error (`No 'Access-Control-Allow-Origin' header`) in Chrome DevTools Console, then added a restricted CORS policy (`FrontendDevPolicy` allowing `http://localhost:3000`) in `backend/AbuAmmar.Api/Program.cs` and verified live data loading.
- Built `frontend/src/components/AddProductForm.tsx` with client-side validation, backend `400`/`409` error handling, and instant table updates upon `201 Created`; live-verified all three scenarios (frontend validation block, backend `409 Conflict` on duplicate barcode `DEMO-0001`, and valid product creation).
- Verified clean Next.js production build (`npm.cmd run build` — 0 TypeScript/build errors, routes `/`, `/_not-found`, `/products`).
- Opened, reviewed, and merged **Pull Request `#2`** (`75a270b`, commit `bb8bab4`) into `main`, pulled `main`, and deleted `feature/frontend-products`.

### Key Concepts Learned in Level 6
- `Node.js` vs. `npm` vs. `package.json` (`dependencies`, `scripts`) vs. `node_modules` (ignored in Git).
- Library (`React`) vs. Framework (`Next.js`, `ASP.NET Core`) vs. ORM (`Entity Framework Core`), and how `TypeScript` compiles to `JavaScript`.
- Next.js App Router (`src/app/.../page.tsx`), `"use client"`, `useState`, `useEffect`, `fetch`, `Promise.all`, and `Tailwind CSS` vs. plain `CSS`.
- `Same-Origin Policy`, `Origin` (protocol + host + port), `CORS`, and why the fix belongs on the Backend (`AddCors` + `UseCors` in `Program.cs`).
- Frontend `Form State` vs. TypeScript DTO mirrors (`CreateProductInput`) vs. Backend DTOs (`CreateProductDto`) and `Entity` models (`Product`).
- Local vs. remote Git state during PR merge (`git pull origin main` required before `git branch -d`).

### Boss Fight Learning Outcome
- Understood that two servers cannot bind to port `3000` simultaneously (`address already in use` / `EADDRINUSE` or auto-shift to `3001` breaking CORS), and that each service must have its own dedicated port (`3000` for Next.js, `5009` for ASP.NET Core) aligned with `API_BASE_URL` and the Backend CORS policy.

### Code Learning Review (Completed ✅)
- **Files reviewed:** `frontend/src/lib/api.ts`, `frontend/src/app/products/page.tsx`, `frontend/src/components/AddProductForm.tsx` (including line-by-line walkthrough of `handleSubmit`), and `backend/AbuAmmar.Api/Program.cs` (CORS).
- **Concepts covered:** `fetch` POST + `response.ok` error checking (`ApiError`), parallel fetching via `Promise.all`, state updates without page reload, `event.preventDefault()`, destructuring `{ errors, payload }`, `try / catch / finally` with `submitting` guard, and `NEXT_PUBLIC_API_URL` environment configuration for later deployment.

---

## Remaining Roadmap & Next Step
- **Next Level — Level 7 — Inventory Logic (`منطق المخزون`):**
  - Incoming deliveries (batches with expiry date & Weighted Average Cost update), outgoing/damaged movements, preventing negative stock in the Backend, database transactions, and low-stock alerts.
- **Upcoming Levels (8 → 12):**
  - Level 8: Security & Auth (password hashing, JWT, OwnerAdmin/Cashier roles, intentional merge conflict).
  - Level 9: Cashier POS, Invoices, Returns & Test-Mode Online Payments (Stripe / Paymob overview + webhooks).
  - Level 10: Testing & Debugging (stack traces, logs, debugger, xUnit tests, Postman, `docs/bug-journal.md`).
  - Level 11: Quality, Security Audit (N+1, SQL injection) & UI/UX Polish.
  - Level 12: Deployment (env vars & secrets, Docker, Google Cloud Run, CI with GitHub Actions, final demo).
