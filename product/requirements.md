# Inventory Management System — Requirements

**Last updated:** 2026-12-05 · **Owner:** Lazaro Hernandez

## Contents

- [Overview](#overview)
  - [Users and roles](#users-and-roles)
- [Functional requirements](#functional-requirements)
- [Data model](#data-model)
- [Non-functional requirements](#non-functional-requirements)
- [Integrations and APIs](#integrations-and-apis)
- [Roadmap and acceptance](#roadmap-and-acceptance)
  - [MVP acceptance criteria](#mvp-acceptance-criteria)
  - [Open questions](#open-questions)

## Overview

The system tracks every stock item's quantity, location and value in real time, from purchase to sale, so a small-to-mid business never oversells, overstocks or loses track of goods.

**In scope:** item catalog, multi-location stock, purchasing and receiving, sales order fulfillment, transfers, adjustments, cycle counts, alerts, reporting, users and permissions.

**Out of scope (v1):** accounting ledger, payroll, manufacturing/bill of materials, shipping label purchasing, customer-facing storefront.

**Assumptions:** one company, 1–10 locations (warehouses or stores), up to 50,000 SKUs, up to 50 concurrent users, web app usable on desktop and phone, single currency.

### Users and roles

| Role | What they do | Key permissions |
| --- | --- | --- |
| Admin | Sets up the system, users, locations | Everything, including settings and deleting records |
| Inventory manager | Owns stock accuracy and replenishment | Items, purchasing, adjustments, counts, reports |
| Warehouse staff | Receives, picks, packs, counts | Receive, pick, transfer, count; no cost data |
| Sales / order desk | Creates and tracks customer orders | Sales orders, view stock availability |
| Viewer / accountant | Reads stock and valuation | Read-only reports and exports |

## Functional requirements

Each requirement has an ID so you can track it in tickets and tests. Priority: **M** = must have for MVP, **S** = should have, **C** = could have later.

### 1. Item catalog

- **FR-1.1 (M)** Create, edit, archive items with SKU (unique), name, description, category, unit of measure, cost, sale price, and photo.
- **FR-1.2 (M)** Search and filter items by SKU, name, barcode, category and supplier; results in under 1 second.
- **FR-1.3 (S)** Item variants (size, color) that share a parent but track stock separately.
- **FR-1.4 (S)** Barcode/UPC per item; generate and print barcode labels.
- **FR-1.5 (S)** Bulk import and export items via CSV with row-level error report.
- **FR-1.6 (C)** Unit conversions (e.g. buy by case of 12, sell by each).

### 2. Stock levels and locations

- **FR-2.1 (M)** Track quantity per item per location; show on hand, reserved (allocated to orders), available (on hand − reserved) and on order.
- **FR-2.2 (M)** Every quantity change is a stock movement record (type, qty, user, timestamp, reference document); quantities are derived from movements, never edited directly.
- **FR-2.3 (M)** Manual stock adjustments with a required reason code (damage, theft, found, correction).
- **FR-2.4 (S)** Transfers between locations with in-transit status until received.
- **FR-2.5 (S)** Bin/shelf locations inside a warehouse.
- **FR-2.6 (S)** Lot/batch and expiry date tracking; first-expired-first-out picking suggestion.
- **FR-2.7 (C)** Serial number tracking per unit.

### 3. Purchasing and receiving

- **FR-3.1 (M)** Supplier records: name, contact, lead time, payment terms, items supplied with supplier SKU and cost.
- **FR-3.2 (M)** Purchase orders: draft → sent → partially received → received → closed (or cancelled).
- **FR-3.3 (M)** Receive against a PO, including partial receipts; receiving increases on-hand stock at the chosen location.
- **FR-3.4 (M)** Reorder point and reorder quantity per item per location; low-stock alert when available ≤ reorder point.
- **FR-3.5 (S)** Suggested PO generator that groups low-stock items by preferred supplier.
- **FR-3.6 (S)** Email or PDF a PO to the supplier.
- **FR-3.7 (C)** Supplier returns.

### 4. Sales orders and fulfillment

- **FR-4.1 (M)** Customer records and sales orders: draft → confirmed → picked → shipped → delivered (or cancelled).
- **FR-4.2 (M)** Confirming an order reserves stock; shipping deducts on-hand; cancelling releases the reservation.
- **FR-4.3 (M)** Block or warn when an order would exceed available stock (configurable: block, warn, or allow backorder).
- **FR-4.4 (S)** Pick lists grouped by location/bin; packing slip PDF.
- **FR-4.5 (S)** Customer returns (RMA) that restock or write off returned goods.
- **FR-4.6 (C)** Partial shipments and backorder tracking.

### 5. Stock counts

- **FR-5.1 (M)** Full physical count: freeze or snapshot expected quantities, enter counted quantities, review variances, post adjustments.
- **FR-5.2 (S)** Cycle counts by category, location or ABC class on a schedule.
- **FR-5.3 (S)** Mobile count screen with barcode scanning via phone camera.

### 6. Alerts and notifications

- **FR-6.1 (M)** In-app dashboard of low-stock and out-of-stock items.
- **FR-6.2 (S)** Daily email digest of low stock, overdue POs and expiring lots.

### 7. Reporting

- **FR-7.1 (M)** Stock on hand by item and location, exportable to CSV.
- **FR-7.2 (M)** Inventory valuation using one costing method (weighted average for MVP; FIFO later).
- **FR-7.3 (M)** Stock movement history per item with filters by date, type and user.
- **FR-7.4 (S)** Sales velocity, days of stock remaining, dead stock (no movement in N days), ABC analysis.
- **FR-7.5 (S)** Dashboard with total stock value, low-stock count, open POs and open orders.

### 8. Users and administration

- **FR-8.1 (M)** Email/password login, password reset, role-based permissions per the roles table.
- **FR-8.2 (M)** Restrict users to specific locations.
- **FR-8.3 (S)** Settings for company info, reason codes, units, number formats for PO/SO numbers.
- **FR-8.4 (C)** Single sign-on (Google, Microsoft).

## Data model

The stock movement ledger is the source of truth; current quantities are a cached sum of movements per item and location.

| Entity | Key fields | Relationships |
| --- | --- | --- |
| Item | id, sku (unique), name, category_id, uom, cost, price, barcode, reorder defaults, is_active | has many StockLevels, SupplierItems |
| Category | id, name, parent_id | has many Items; nested |
| Location | id, name, type (warehouse/store), address, is_active | has many Bins, StockLevels |
| Bin | id, location_id, code | belongs to Location |
| StockLevel | item_id, location_id, on_hand, reserved, on_order, reorder_point, reorder_qty | unique per item + location |
| StockMovement | id, item_id, location_id, bin_id, lot_id, qty (+/−), type, reference_type, reference_id, unit_cost, user_id, created_at | immutable; never updated or deleted |
| Lot | id, item_id, lot_number, expiry_date | has many StockMovements |
| Supplier | id, name, email, phone, lead_time_days, terms | has many SupplierItems, PurchaseOrders |
| SupplierItem | supplier_id, item_id, supplier_sku, cost, is_preferred | join table |
| PurchaseOrder | id, number, supplier_id, location_id, status, expected_date, totals | has many PO lines; receipts create movements |
| Customer | id, name, email, phone, addresses | has many SalesOrders |
| SalesOrder | id, number, customer_id, location_id, status, totals | has many SO lines; reserves and ships stock |
| Transfer | id, from_location_id, to_location_id, status | has many transfer lines |
| StockCount | id, location_id, status, started_at, posted_at | has many count lines with expected vs counted |
| User | id, name, email, role, location_ids | creates movements and documents |
| AuditLog | id, user_id, entity, entity_id, action, before, after, created_at | covers all non-movement changes |

Movement types: `receipt`, `shipment`, `adjustment`, `transfer_out`, `transfer_in`, `count_adjustment`, `return_in`, `return_out`.

## Non-functional requirements

| ID | Area | Requirement |
| --- | --- | --- |
| NFR-1 | Data integrity | Stock updates are transactional; two users shipping the last unit at once cannot drive available stock below zero (row locking or optimistic concurrency). |
| NFR-2 | Performance | Pages and searches load in under 1 s at p95 with 50,000 SKUs and 1 million movements; reports under 5 s. |
| NFR-3 | Scalability | Supports 50 concurrent users without degradation; schema allows 10x growth. |
| NFR-4 | Security | HTTPS only; passwords hashed (bcrypt/argon2); role checks enforced server-side on every endpoint; session timeout after 30 min idle. |
| NFR-5 | Auditability | Every create, edit, delete and stock change records who, what, when, before and after; logs are read-only. |
| NFR-6 | Reliability | 99.5% uptime; nightly backups kept 30 days; restore tested quarterly; recovery point ≤ 24 h. |
| NFR-7 | Usability | Responsive on phones (360 px wide) for receiving and counting; core task (receive a PO) in ≤ 5 clicks. |
| NFR-8 | Accessibility | Meets WCAG 2.1 AA for contrast, keyboard navigation and labels. |
| NFR-9 | Maintainability | Automated tests cover stock calculation logic at ≥ 90%; CI runs tests on every commit. |
| NFR-10 | Data export | All data exportable to CSV so the business is never locked in. |

## Integrations and APIs

The MVP needs only CSV import/export and email; build a clean REST API from day one so later integrations plug in without rework.

- **INT-1 (M)** REST API with token auth covering items, stock levels, movements, POs and sales orders; JSON; paginated lists.
- **INT-2 (M)** Transactional email for password reset, PO to supplier, and alert digests.
- **INT-3 (S)** Webhooks on stock-level change, low stock, order status change.
- **INT-4 (S)** Barcode scanning via USB/Bluetooth scanners (keyboard input) and phone camera.
- **INT-5 (C)** E-commerce sync (Shopify, WooCommerce): pull orders, push available quantities.
- **INT-6 (C)** Accounting sync (QuickBooks, Xero): push POs as bills, sales as invoices, valuation journal.
- **INT-7 (C)** Shipping carriers for rates and tracking numbers.

## Roadmap and acceptance

Build the MVP (all **M** items) first; it is usable on its own for a single business tracking stock across locations.

1. **Phase 1 — MVP:** catalog, stock per location, movement ledger, adjustments, suppliers, POs and receiving, sales orders with reservations, full counts, low-stock alerts, core reports, roles, REST API.
2. **Phase 2 — Operations:** variants, barcodes and scanning, transfers, bins, lots/expiry, cycle counts, pick lists, returns, suggested POs, email digests, webhooks.
3. **Phase 3 — Growth:** FIFO costing, serial numbers, unit conversions, e-commerce and accounting sync, SSO, advanced analytics.

### MVP acceptance criteria

- [ ] Receiving 10 units on a PO raises on hand by exactly 10 at the chosen location and writes one receipt movement.
- [ ] Confirming a sales order for 4 units raises reserved by 4 and lowers available by 4; shipping lowers on hand by 4 and reserved by 4.
- [ ] Two simultaneous orders for the last unit: one succeeds, the other is blocked or backordered per settings.
- [ ] Summing all movements for any item and location equals its on-hand quantity.
- [ ] Posting a count with variances creates `count_adjustment` movements and an audit entry for each line.
- [ ] An item at or below its reorder point appears on the low-stock dashboard within 1 minute.
- [ ] Warehouse staff cannot see cost or valuation fields, through the UI or the API.
- [ ] Valuation report total equals the sum of on-hand × weighted average cost across all items.

### Open questions

- What does the business sell (retail goods, parts, food, medical)? This decides whether lots, expiry and serials move into the MVP.
- How many locations, SKUs and users at launch, and in 3 years?
- Is the system internal only, or does it need to sync with an existing store or accounting tool on day one?
- Is offline use needed in warehouses with poor signal?
- Which costing method does your accountant require: weighted average or FIFO?
- Preferred tech stack and hosting (e.g. Postgres + a web framework, cloud provider)?
