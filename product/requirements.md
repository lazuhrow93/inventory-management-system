# Inventory Management System — Requirements

**Last updated:** 2026-12-20 · **Owner:** Lazaro Hernandez

## Contents

- [Overview](#overview)
  - [Users and roles](#users-and-roles)
- [Functional requirements](#functional-requirements)
- [Quality expectations](#quality-expectations)
- [Connections to other tools](#connections-to-other-tools)
- [Roadmap and acceptance](#roadmap-and-acceptance)
  - [MVP acceptance criteria](#mvp-acceptance-criteria)
  - [Open questions](#open-questions)

## Overview

The system tracks every stock item's quantity, location and value in real time, from purchase to sale, so a small-to-mid business never oversells, overstocks or loses track of goods.

**In scope:** item catalog, multi-location stock, purchasing and receiving, sales order fulfillment, transfers, adjustments, cycle counts, alerts, reporting, users and permissions.

**Out of scope (v1):** accounting ledger, payroll, manufacturing/bill of materials, shipping label purchasing, customer-facing storefront.

**Assumptions:** one company, 1–10 locations (warehouses or stores), up to 50,000 SKUs, up to 50 concurrent users, works on computers and phones, single currency.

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
- **FR-1.3 (S)** Products that come in versions, such as sizes or colors.
  - Example: a "Classic Tee" in S, M and L and in black and white is one product with 6 versions.
  - Each version has its own code, barcode, stock count and reorder level, so the system knows you're out of Medium Black even with 40 tees in stock.
  - Details the versions share (name, description, category, supplier, price) are entered once.
  - Reports can show the product's total or each version separately.
- **FR-1.4 (S)** Barcode/UPC per item; generate and print barcode labels.
  - A UPC (Universal Product Code) is the standard 12-digit barcode printed on most retail packaging; manufacturers register it, so the same product has the same UPC in every store.
  - Items that already have a UPC can be scanned as-is; items without one (your own products, loose parts) get a barcode label printed by the system.
- **FR-1.5 (S)** Bulk import and export items via CSV with row-level error report.
- **FR-1.6 (C)** Unit conversions (e.g. buy by case of 12, sell by each).

### 2. Stock levels and locations

- **FR-2.1 (M)** Track quantity per item per location; show on hand, reserved (allocated to orders), available (on hand − reserved) and on order.
- **FR-2.2 (M)** Every change to stock is recorded with what changed, who did it, when, and why (for example, which order or delivery). Quantities change only through these recorded actions, never by typing over a number.
- **FR-2.3 (M)** Manual stock adjustments with a required reason code (damage, theft, found, correction).
- **FR-2.4 (S)** Transfers between locations with in-transit status until received.
- **FR-2.5 (S)** Bin/shelf locations inside a warehouse.
- **FR-2.6 (S)** Lot/batch and expiry date tracking; staff are told to pick the soonest-expiring stock first.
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
- **FR-4.5 (S)** Customer returns that restock or write off returned goods.
- **FR-4.6 (C)** Partial shipments and backorder tracking.

### 5. Stock counts

- **FR-5.1 (M)** Full physical count: freeze or snapshot expected quantities, enter counted quantities, review variances, post adjustments.
- **FR-5.2 (S)** Cycle counts on a schedule, by category, location, or how valuable and fast-moving items are.
- **FR-5.3 (S)** Mobile count screen with barcode scanning via phone camera.

### 6. Alerts and notifications

- **FR-6.1 (M)** In-app dashboard of low-stock and out-of-stock items.
- **FR-6.2 (S)** Daily email digest of low stock, overdue POs and expiring lots.

### 7. Reporting

- **FR-7.1 (M)** Stock on hand by item and location, exportable to CSV.
- **FR-7.2 (M)** Total value of inventory on hand, by item, category and location.
- **FR-7.3 (M)** Stock movement history per item with filters by date, type and user.
- **FR-7.4 (S)** Sales velocity, days of stock remaining, dead stock (items that haven't sold in a set number of days), items ranked by value.
- **FR-7.5 (S)** Dashboard with total stock value, low-stock count, open POs and open orders.

### 8. Users and administration

- **FR-8.1 (M)** Each person signs in with their own account and can reset a forgotten password; what they can see and do depends on their role (see Users and roles).
- **FR-8.2 (M)** Restrict users to specific locations.
- **FR-8.3 (S)** Settings for company info, reason codes, units, and how purchase and sales order numbers look.
- **FR-8.4 (C)** Sign in with a Google or Microsoft work account.

## Quality expectations

| Area | Expectation |
| --- | --- |
| Accuracy | Stock numbers are always correct, even when several people work at once; two people can never both sell the last unit. |
| Speed | Screens and searches feel instant; reports open within a few seconds, even with tens of thousands of products. |
| Security | Only signed-in users get in, and each person sees and does only what their role allows. |
| History | Every change to products, orders and stock shows who made it, when, and what it was before; nobody can edit or erase this history. |
| Availability | The system is available during business hours and data is backed up daily, so at most one day of work could be lost. |
| Mobile | Receiving, picking and counting work comfortably on a phone. |
| Ease of use | Common tasks, like receiving a delivery, take a few clicks and need no training manual. |
| Accessibility | Usable with a keyboard alone and readable for people with low vision. |
| Your data | The business can export all of its data to a spreadsheet at any time. |

## Connections to other tools

The first version needs only spreadsheet import/export and email; connections to other business tools come later.

- **INT-1 (M)** Import and export products, stock and orders as spreadsheets.
- **INT-2 (M)** Send emails for password resets, purchase orders to suppliers, and alerts.
- **INT-3 (S)** Work with handheld barcode scanners and a phone's camera.
- **INT-4 (S)** Other business tools can read stock levels and be notified when stock or orders change.
- **INT-5 (C)** Online store (e.g. Shopify, WooCommerce): bring in web orders automatically and keep the store's stock numbers up to date.
- **INT-6 (C)** Accounting software (e.g. QuickBooks, Xero): send purchases, sales and inventory value automatically.
- **INT-7 (C)** Shipping carriers: get shipping rates and tracking numbers.

## Roadmap and acceptance

Build the MVP (all **M** items) first; it is usable on its own for a single business tracking stock across locations.

1. **Phase 1 — MVP:** catalog, stock per location, stock history, adjustments, suppliers, POs and receiving, sales orders with reservations, full counts, low-stock alerts, core reports, roles and permissions.
2. **Phase 2 — Operations:** variants, barcodes and scanning, transfers, bins, lots/expiry, cycle counts, pick lists, returns, suggested POs, email digests.
3. **Phase 3 — Growth:** serial numbers, unit conversions, online store and accounting connections, Google/Microsoft sign-in, deeper sales analysis.

### MVP acceptance criteria

- [ ] Receiving 10 units on a PO raises on hand by exactly 10 at the chosen location and the history shows one receipt with who received it and when.
- [ ] Confirming a sales order for 4 units raises reserved by 4 and lowers available by 4; shipping lowers on hand by 4 and reserved by 4.
- [ ] Two simultaneous orders for the last unit: one succeeds, the other is blocked or backordered per settings.
- [ ] For any item and location, the stock history adds up exactly to the quantity on hand.
- [ ] Posting a count with variances updates the quantities and records each correction in the stock history.
- [ ] An item at or below its reorder point appears on the low-stock dashboard within 1 minute.
- [ ] Warehouse staff cannot see cost or valuation fields anywhere in the system.
- [ ] The inventory value report total matches the value of every item's stock added together.

### Open questions

- What does the business sell (retail goods, parts, food, medical)? This decides whether lots, expiry and serials move into the MVP.
- How many locations, SKUs and users at launch, and in 3 years?
- Is the system internal only, or does it need to sync with an existing store or accounting tool on day one?
- Is offline use needed in warehouses with poor signal?
- How should inventory be valued: at average purchase cost, or oldest stock sold first? Check with your accountant.
