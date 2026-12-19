# Abu Ammar Supermarket — Requirements Document

**Document Status:** Approved MVP Requirements  
**Date:** 2026-12-19  
**Project:** Abu Ammar Supermarket (Single-Store Web Application)  
**Release:** First Release (MVP)

---

## 1. Project Overview and Approved Technical Decisions

**Abu Ammar Supermarket** is a custom web application built for a single supermarket.

The purpose of the first release (MVP) is to replace error-prone manual operations with a unified, role-based web system covering core daily workflows: products and categories, suppliers, inventory movements (including batch expiry tracking and damaged goods), POS sales and invoicing, returns, login and role-based permissions, operational and gross profit reports, and test-mode online payments.

### Locale and Interface
- **Currency:** Egyptian Pound (EGP)
- **Interface Language & Layout:** Arabic, with right-to-left (RTL) layout

### Confirmed Technical Stack and Deployment
- **Frontend:** Next.js + TypeScript
- **Backend:** ASP.NET Core Web API using C#
- **Database:** PostgreSQL with Entity Framework Core
- **Deployment Target:** Google Cloud Run

### Technical and Learning Roadmap Note
This document defines **what** the system must do and records the agreed technical decisions. It is not a programming tutorial or implementation guide. Technical concepts such as PostgreSQL, Entity Framework Core, database transactions, authentication, and deployment to Google Cloud Run will be introduced and implemented in their respective stages of the project's agreed learning roadmap.

---

## 2. Customer Interview Findings

The customer interview identified eight operational problems at Abu Ammar Supermarket. The table below maps each problem to the approved MVP scope without adding deferred features to the first release.

| # | Customer Problem | Status in First Release (MVP) | Notes |
|---|---|---|---|
| 1 | Sales and calculations are recorded manually using paper and calculators. | **Addressed by MVP** | Covered by POS sales, sequential invoices, returns, and the Daily Sales report. |
| 2 | Product prices are sometimes forgotten or entered incorrectly. | **Addressed by MVP** | Covered by centralized product management and preventing Cashiers from changing product prices. |
| 3 | Product expiry dates are checked manually, so expired products may be missed. | **Addressed by MVP** | Covered by tracking expiry dates per incoming stock batch and identifying expired and near-expiry products. |
| 4 | Products sometimes run out unexpectedly. | **Addressed by MVP** | Covered by automatic stock deduction, overselling prevention, incoming/outgoing movements, and product-specific low-stock thresholds with the Low-Stock Products report. |
| 5 | Supplier information and purchasing records are disorganized. | **Addressed by MVP (Core)** | Covered by supplier records and incoming stock deliveries (quantity, cost, supplier, and date). Supplier debt tracking remains deferred (see Section 5). |
| 6 | Cash discrepancies occur, and the owner cannot easily identify their causes. | **Partially Addressed** | Covered by sequential invoices, payment method recording (cash and electronic wallet), returns tracking, Daily Sales reporting, and the audit log. Dedicated cash-drawer/shift reconciliation is **To Be Confirmed** (see Section 7.2). |
| 7 | Customer debts and supplier debts are tracked informally. | **Deferred (Out of Scope)** | Excluded from the first release; see Section 5. |
| 8 | Operating expenses are not organized in one place. | **Deferred (Out of Scope)** | Excluded from the first release; see Section 5. |

---

## 3. User Roles

Only two user roles are defined for the MVP. Each employee must have an individual account.

| Role | Permissions & Responsibilities | Restrictions |
|---|---|---|
| **Owner/Admin** | Full management access to the MVP. Manages user accounts, products, categories, suppliers, inventory, sales, returns, and all reports. Can view business profits (Gross Profit Report). | None specified for the MVP. |
| **Cashier** | Can record sales and issue invoices. | Cannot change product prices. Cannot view profit reports. Additional visibility limits are **To Be Confirmed** (see Section 7.2). |

No additional roles are included in the MVP.

---

## 4. Approved MVP Functional Requirements

### 4.1 Product and Category Management
- Create, view, update, and manage product records containing:
  - Product name
  - Barcode
  - Category
  - Purchase cost
  - Selling price
  - Quantity
  - Product-specific low-stock threshold
- Use simple, **non-nested categories** in the MVP.

### 4.2 Supplier Information Management
- Maintain organized supplier information records for the supermarket.

### 4.3 Inventory Management and Movements
- Record every **incoming stock delivery** with its quantity, cost, supplier, and date.
- **Sales automatically deduct** sold quantities from available stock.
- **Prevent selling** quantities greater than available stock.
- Record **damaged stock** as an outgoing inventory movement with a reason.
- Track **expiry dates by incoming stock batch** and identify expired and near-expiry products.

### 4.4 Costing and Profit Tracking
- Use **Weighted Average Cost** as the initially approved inventory costing method.
- Preserve the **cost basis used by historical sales** so that later purchase-price changes do not rewrite historical profit.
- Reflect **returns** accurately in sales totals and gross profit calculations.
- **Net Profit** is out of scope for the MVP because expense management is deferred.

### 4.5 POS, Invoices, and Payments
- Record point-of-sale (POS) transactions in **Egyptian Pound (EGP)** through an **Arabic, right-to-left (RTL)** interface.
- Generate **sequential invoice numbers** and record the date and time of each invoice.
- Record **cash** and **electronic-wallet** payments as actual payment methods.

### 4.6 Returns
- Link every return to its **original sales invoice**.
- Support both **full and partial returns**.
- Record the **refunded amount**.
- Return **saleable products** to available stock.
- Do **not** return **damaged products** to available stock.
- Record **who** processed each return and **when**.

### 4.7 Login, User Accounts, and Role-Based Permissions
- Each employee has an **individual account**.
- **Owner/Admin** manages user accounts.
- Authenticate users before granting access to the application.
- Enforce role-based permissions separating **Owner/Admin** and **Cashier** access.
- Prevent Cashiers from changing product prices or viewing profit reports.

### 4.8 MVP Reports
The MVP includes four reports:
1. **Daily Sales**
2. **Best-Selling Products**
3. **Low-Stock Products**
4. **Gross Profit** (showing total sales, cost of goods sold, and gross profit)

### 4.9 Online Payment (Test Mode Only)
- Online payment gateway integration must remain in **test mode only** for the MVP (no live/production transactions).
- **Test transactions must be distinguishable** from actual sales totals.

---

## 5. Out-of-Scope Features (First Release)

The following features are explicitly excluded from the MVP and must not be implemented in the first release:

- Home delivery and online shopping.
- Customer and supplier debt management.
- Expense management.
- Net profit reporting.
- Promotions and discounts.
- Advanced analytics.

---

## 6. Non-Functional Requirements

### 6.1 Security and Access Control
- Authenticated access is required for all application operations.
- Passwords must be **securely hashed**.
- Role-based access control must be enforced consistently so restricted users cannot perform unauthorized actions (such as changing product prices) or access restricted data (such as profit reports).

### 6.2 Data Backup
- The system must support **data backups stored separately from the supermarket computer** to protect business records against loss.
- Backup schedule, retention, and restore-testing details are **To Be Confirmed** (see Section 7.2).

### 6.3 Audit Log
- The system must maintain an **audit log** recording important operations, the **responsible user**, and the **timestamp**.
- Exact event list, captured fields, and retention rules are **To Be Confirmed** (see Section 7.2).

---

## 7. Confirmed Decisions and Remaining Open Questions

### 7.1 Summary of Confirmed Decisions
- **Scope:** Single-store custom web application for **Abu Ammar Supermarket**.
- **Locale:** Currency is **EGP**; interface is **Arabic (RTL)**.
- **Technical stack & deployment:** **Next.js + TypeScript** (frontend), **ASP.NET Core Web API using C#** (backend), **PostgreSQL with Entity Framework Core** (database), deployed to **Google Cloud Run**.
- **Products & categories:** Simple non-nested categories; products store name, barcode, category, purchase cost, selling price, quantity, and per-product low-stock threshold.
- **Inventory & expiry:** Incoming deliveries record quantity, cost, supplier, and date; sales auto-deduct stock and prevent overselling; damaged stock is logged as an outgoing movement with a reason; expiry dates are tracked per incoming batch with expired/near-expiry identification.
- **Costing & profit:** Weighted Average Cost; historical sale cost basis is preserved; returns adjust sales and gross profit; Net Profit is out of scope.
- **Returns:** Linked to original invoice, full or partial, refunded amount recorded, saleable items restocked, damaged items not restocked, processor and timestamp recorded.
- **POS & payments:** Sequential invoice numbers with date/time; cash and electronic wallet as actual payment methods; online payment gateway in test mode only and separated from actual sales totals.
- **Roles & security:** Only Owner/Admin and Cashier; individual accounts managed by Owner/Admin; securely hashed passwords; audit log; backups stored separately from the supermarket computer.
- **MVP reports:** Daily Sales, Best-Selling Products, Low-Stock Products, and Gross Profit.
- **Deferred:** Home delivery/online shopping, customer/supplier debt management, expense management, net profit reporting, promotions/discounts, and advanced analytics.

### 7.2 Remaining Open Questions (To Be Confirmed)

Only genuinely unresolved business and operational details remain open for confirmation prior to their corresponding implementation stages:

1. **Timezone and tax rules:** What timezone and tax/VAT rules (if any) apply to sales and invoices?
2. **Product archiving:** How should products with historical sales or inventory records be deactivated or archived?
3. **Supplier contact fields:** What exact contact fields are required for each supplier record (e.g., phone, address, contact person, notes)?
4. **Near-expiry threshold:** How many days before a batch's expiry date should a product be flagged as "near-expiry"?
5. **Stocktake adjustments:** How should manual stock-count adjustments (outside of sales, deliveries, returns, and damaged goods) be recorded?
6. **Return policy details:** Is there a maximum return window or approval requirement for Cashiers vs. Owner/Admin to process returns?
7. **Cash-drawer / shift tracking:** Is dedicated cash-drawer/shift reconciliation deferred to a later release?
8. **Invoice format and POS hardware:** What printed/digital invoice format (e.g., thermal receipt, A4) and POS hardware (e.g., barcode scanner, receipt printer) are needed?
9. **Cashier visibility permissions:** Beyond being blocked from changing product prices and viewing profit reports, can Cashiers view stock levels, supplier records, or non-profit reports?
10. **Test payment gateway:** Which online payment gateway provider will be used for test-mode integration?
11. **Report details:** What ranking basis (quantity vs. revenue), selectable date ranges, and export formats (if any) are needed for the four MVP reports?
12. **Account and password policies:** What login identifier (username vs. email), password complexity rules, account recovery process, and session timeout apply?
13. **Backup configuration:** What backup frequency, retention period, off-site storage service, and restore-testing schedule are required?
14. **Audit log details:** Which exact operations must be logged, what extra detail (e.g., old/new values, record ID) should each entry capture, who can view the log, and how long should logs be retained?
15. **Browser support and launch timeline:** Which browsers must be supported, and what is the target launch timeline?
