# Abu Ammar Supermarket — Technical Architecture Document

**Document Status:** Level 3 — System Design (Draft Architecture Specification)  
**Date:** 2026-12-19  
**Project:** Abu Ammar Supermarket (Single-Store Web Application)  
**Requirements Reference:** [`docs/requirements.md`](requirements.md)  
**Release:** First Release (MVP)

> **Status Legend**
> - **Confirmed Decision:** Explicitly approved in planning and/or [`docs/requirements.md`](requirements.md).
> - **Preliminary Design:** Agreed starting point for design; subject to refinement during implementation.
> - **Deferred to Level 4 or Later:** Not finalized yet; will be designed and confirmed in the appropriate roadmap stage.

---

## 1. Project Overview

**Abu Ammar Supermarket** is a single-store custom web application intended to replace manual paper-based operations with a unified, role-based system.

### Confirmed MVP Scope
- Products and categories.
- Suppliers.
- Inventory movements and batch expiry tracking.
- Point of Sale (POS) and sales invoices.
- Sales returns.
- User authentication and role-based permissions.
- Basic operational reports and gross profit.
- Test-mode online payments.
- Audit logging.

### Confirmed Locale and Currency
- **Interface language and layout:** Arabic, right-to-left (RTL).
- **Currency:** Egyptian Pound (EGP).

---

## 2. Confirmed Technology Stack

| Layer / Area | Confirmed Technology |
|---|---|
| **Frontend** | Next.js + TypeScript |
| **Backend** | ASP.NET Core Web API using C# |
| **Database** | PostgreSQL |
| **ORM** | Entity Framework Core |
| **Deployment Target** | Google Cloud Run |

These decisions are **confirmed**. Alternative technologies are not part of the agreed design.

---

## 3. High-Level System Architecture *(Confirmed Decision)*

The application follows a layered web architecture:

`Browser → Next.js Frontend → ASP.NET Core Web API → PostgreSQL Database`

```mermaid
flowchart LR
    B["Browser (Arabic RTL UI)"]
    FE["Next.js Frontend\n(TypeScript)"]
    API["ASP.NET Core Web API\n(C# + EF Core)"]
    DB[("PostgreSQL Database")]

    B <-->|"UI interaction / HTTP"| FE
    FE <-->|"REST API requests / JSON responses"| API
    API <-->|"Queries & persistence\nvia Entity Framework Core"| DB
```

### Component Responsibilities

| Component | Responsibility |
|---|---|
| **Browser** | Renders the Arabic (RTL) web application for Owner/Admin and Cashier users and captures user input. |
| **Next.js Frontend (TypeScript)** | Handles the user interface (pages, forms, tables, and navigation) and sends API requests to the backend. Displays responses and validation feedback. |
| **ASP.NET Core Web API (C#)** | Handles business logic, request validation, authentication, role-based authorization, and database operations. Acts as the single authority enforcing business rules and permissions. |
| **Entity Framework Core** | ORM used inside the ASP.NET Core backend to map application data models to PostgreSQL tables and execute database operations. |
| **PostgreSQL Database** | Stores the application's persistent data (products, categories, suppliers, inventory batches/movements, sales, returns, users, and audit logs). |

### Request and Response Flow
1. A user interacts with a page or form in the **Browser**.
2. The **Next.js Frontend** sends an HTTP request to the **ASP.NET Core Web API**.
3. The **ASP.NET Core Web API** authenticates the request, checks the user's role/permissions, validates input, and applies business rules.
4. When persistence is required, the backend uses **Entity Framework Core** to read from or write to **PostgreSQL**.
5. The API returns a structured response (or error) to the **Next.js Frontend**, which updates the user interface in the **Browser**.

---

## 4. Database Design — 11 Provisionally Agreed Tables *(Preliminary Design)*

The MVP database design currently comprises **11 provisionally agreed tables**: **7** from the original design and **4** added and approved during Level 3 system design.

| # | Table | Origin | Purpose |
|---|---|---|---|
| 1 | `Products` | Original design | Product information, barcode, category, purchase cost, selling price, quantity, and low-stock threshold. |
| 2 | `Categories` | Original design | Product categories. Categories are flat (non-nested) in the MVP. |
| 3 | `Suppliers` | Original design | Supplier information. |
| 4 | `StockMovements` | Original design | Records incoming, outgoing, and damaged stock movements. |
| 5 | `Sales` | Original design | Sales invoice header and transaction-level information. |
| 6 | `SaleItems` | Original design | Individual products and quantities within a sale, including the historical selling price at the time of sale. |
| 7 | `Users` | Original design | User accounts and roles. |
| 8 | `InventoryBatches` | Added during Level 3 | Incoming stock batches and their expiry dates. |
| 9 | `SalesReturns` | Added during Level 3 | Return transaction information linked to the original sale. |
| 10 | `SalesReturnItems` | Added during Level 3 | Individual products and quantities included in a return, including whether returned items are good (saleable) or damaged. |
| 11 | `AuditLogs` | Added during Level 3 | Records important actions, the responsible user, and the time of the action. |

### Important Design Boundaries *(Deferred to Level 4)*
- These **11 tables are provisionally agreed**, not finalized schemas.
- Detailed **columns, data types, relationships, foreign keys, constraints, and indexes** have **not** been finalized yet and will be designed during **Level 4 (Database Design and Implementation)**.
- To support batch-level stock tracking, `StockMovements` may need to reference `InventoryBatches`; this relationship will be finalized in Level 4.
- Storage details for **test-mode payment records** (whether stored in a dedicated table or alongside `Sales`) are not yet decided and will be confirmed during database design.

---

## 5. API Design — Preliminary Endpoint Contract *(Preliminary Design)*

> **Note:** All endpoints listed below are **preliminary design specifications only**. None of them are implemented yet, and exact request/response payloads, status codes, query parameters, and pagination rules are subject to refinement during implementation.

### 5.1 Products and Categories
Manages the product catalog and flat product categories.

| Method | Endpoint |
|---|---|
| `GET` | `/api/products` |
| `GET` | `/api/products/{id}` |
| `POST` | `/api/products` |
| `PUT` | `/api/products/{id}` |
| `DELETE` | `/api/products/{id}` |
| `GET` | `/api/categories` |
| `GET` | `/api/categories/{id}` |
| `POST` | `/api/categories` |
| `PUT` | `/api/categories/{id}` |
| `DELETE` | `/api/categories/{id}` |

### 5.2 Suppliers
Manages supplier information records used for incoming stock deliveries.

| Method | Endpoint |
|---|---|
| `GET` | `/api/suppliers` |
| `GET` | `/api/suppliers/{id}` |
| `POST` | `/api/suppliers` |
| `PUT` | `/api/suppliers/{id}` |
| `DELETE` | `/api/suppliers/{id}` |

### 5.3 Inventory
Manages stock overview, low-stock and expiry queries, stock movements (incoming, outgoing, damaged), and batch details.

| Method | Endpoint |
|---|---|
| `GET` | `/api/inventory` |
| `GET` | `/api/inventory/low-stock` |
| `GET` | `/api/inventory/expired` |
| `GET` | `/api/inventory/near-expiry` |
| `POST` | `/api/inventory/stock-in` |
| `POST` | `/api/inventory/stock-out` |
| `POST` | `/api/inventory/damaged` |
| `GET` | `/api/inventory/movements` |
| `GET` | `/api/inventory/batches/{id}` |

### 5.4 Sales
Records POS sales transactions and retrieves invoice headers and line items.

| Method | Endpoint |
|---|---|
| `GET` | `/api/sales` |
| `GET` | `/api/sales/{id}` |
| `POST` | `/api/sales` |
| `GET` | `/api/sales/{id}/items` |

### 5.5 Sales Returns
Creates and retrieves full or partial returns linked to original sales invoices.

| Method | Endpoint |
|---|---|
| `GET` | `/api/returns` |
| `GET` | `/api/returns/{id}` |
| `POST` | `/api/sales/{saleId}/returns` |

### 5.6 Users and Authentication
Handles user login/logout, current-user lookup, and Owner/Admin user-account management.

| Method | Endpoint |
|---|---|
| `POST` | `/api/auth/login` |
| `POST` | `/api/auth/logout` |
| `GET` | `/api/auth/me` |
| `GET` | `/api/users` |
| `GET` | `/api/users/{id}` |
| `POST` | `/api/users` |
| `PUT` | `/api/users/{id}` |
| `DELETE` | `/api/users/{id}` |

### 5.7 Reports
Provides the four agreed MVP reports.

| Method | Endpoint |
|---|---|
| `GET` | `/api/reports/daily-sales` |
| `GET` | `/api/reports/gross-profit` |
| `GET` | `/api/reports/low-stock` |
| `GET` | `/api/reports/best-selling` |

### 5.8 Audit Logs
Provides read-only access to recorded audit trail entries.

| Method | Endpoint |
|---|---|
| `GET` | `/api/audit-logs` |
| `GET` | `/api/audit-logs/{id}` |

### 5.9 Test Payments
Supports online payment gateway integration strictly in test mode and keeps test transactions distinguishable from actual sales.

| Method | Endpoint |
|---|---|
| `POST` | `/api/payments/test` |
| `GET` | `/api/payments/{id}` |

---

## 6. Team Responsibilities *(Confirmed Design Model)*

The following areas describe **responsibilities**, not necessarily five separate employees. In this project, one person or a small team may cover multiple areas.

| Role / Area | Responsibilities |
|---|---|
| **Frontend Developer** | User interface, pages, forms, tables, Arabic RTL layout, and API communication. |
| **Backend Developer** | Business logic, API endpoints, validation, authorization, and database operations. |
| **Database Responsibilities** | Data structure, relationships, constraints, and persistence. |
| **QA Engineer** | Testing business rules, permissions, calculations, and error cases. |
| **DevOps Engineer** | Deployment, configuration, monitoring, and operational support. |

---

## 7. User Roles and Permissions *(Confirmed Decision)*

Only two user roles exist in the MVP. Each employee has an individual account managed by the Owner/Admin.

| Role | Access & Responsibilities | Restrictions |
|---|---|---|
| **Owner/Admin** | Full management access to MVP modules. Manages products, categories, suppliers, inventory, users, sales, and reports. Can view business profits. | None specified for the MVP. |
| **Cashier** | Can record sales and issue invoices. | Cannot change product prices. Cannot view profits. |

**Security Enforcement Rule:** Authorization **must be enforced by the backend** (ASP.NET Core Web API), not only by hiding buttons or pages in the Next.js frontend.

---

## 8. Important Business Rules *(Confirmed Decisions)*

1. Sales automatically deduct sold quantities from available stock.
2. The system must prevent selling more than the available stock and prevent negative inventory.
3. Incoming stock records quantity, cost, supplier, and date.
4. Inventory expiry is tracked per incoming batch.
5. Expired and near-expiry products must be identifiable.
6. **Weighted Average Cost** is the approved inventory costing method.
7. Historical selling prices must be preserved in `SaleItems`, even if the product's current selling price changes later (and per [`docs/requirements.md`](requirements.md), historical sale cost basis must also be preserved so later purchase-price changes do not rewrite historical profit).
8. Returns must be linked to the original sales invoice.
9. Both **full and partial returns** are supported.
10. Good (saleable) returned products go back into available stock; damaged returned products do **not**.
11. Return actions must record the responsible employee and the timestamp.
12. Invoices have sequential invoice numbers and date/time.
13. Actual payment methods include **cash** and **electronic wallet**.
14. Online gateway payments are **test-mode only**. Test transactions must not be counted as real sales.
15. Important actions must be recorded in `AuditLogs` (responsible user and timestamp).

---

## 9. MVP Reports *(Confirmed Decision)*

The MVP includes these four reports:

1. **Daily Sales**
2. **Gross Profit** *(total sales, cost of goods sold, and gross profit)*
3. **Low-Stock Products**
4. **Best-Selling Products**

**Net profit** reporting and **expense management** are deferred and are not part of the MVP.

---

## 10. Out-of-Scope Features *(Confirmed Decision — per [`docs/requirements.md`](requirements.md))*

The following features are explicitly excluded from the first release (MVP):

- Home delivery and online shopping / ordering.
- Customer debt tracking / management.
- Supplier debt tracking / management.
- Expense management.
- Net profit reporting.
- Promotions and discounts.
- Advanced analytics.

---

## 11. Details Deferred to Level 4 or Later

The following items are intentionally **not** decided in this document and will be addressed in their appropriate upcoming stage:

- Detailed table schemas: exact columns, data types, primary/foreign keys, constraints, and indexes (including whether `StockMovements` references `InventoryBatches`, and where test-payment records are stored).
- Exact API request/response JSON schemas, HTTP status codes, filtering, sorting, and pagination contracts.
- Authentication mechanism details (e.g., JWT vs. cookie-based sessions), password policy, and session timeouts.
- Exact `AuditLogs` event list and captured metadata fields.
- Near-expiry warning window (number of days before expiry).
- Product archiving/deletion behavior for products with historical records, and manual stocktake adjustment rules.
- Exact test-mode payment gateway provider.
- Backup frequency, retention, off-site storage service, and restore-testing procedure on Google Cloud Run.
- Remaining operational questions tracked in Section 7.2 of [`docs/requirements.md`](requirements.md).
