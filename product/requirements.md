# Inventory Management System — Requirements

**Last updated:** 2026-12-20 · **Owner:** Lazaro Hernandez

## Contents

- [Overview](#overview)
  - [Users and roles](#users-and-roles)
- [Product requirements](#product-requirements)
- [Quality expectations](#quality-expectations)
- [Connections to other tools](#connections-to-other-tools)
- [Roadmap and acceptance](#roadmap-and-acceptance)
  - [MVP acceptance criteria](#mvp-acceptance-criteria)
  - [Open questions](#open-questions)

## Overview

The system tracks every stock item's quantity, location and value in real time, from purchase to sale, so a small-to-mid business never oversells, overstocks or loses track of goods.

**In scope:** item catalog, multi-location stock, purchasing and receiving, sales order fulfillment, transfers, adjustments, cycle counts, alerts, reporting, users and permissions.

**Out of scope (v1):** accounting ledger, payroll, manufacturing/bill of materials, shipping label purchasing, customer-facing storefront.

**Assumptions:** one company, 1–10 locations (warehouses or stores), up to 50,000 products, up to 50 concurrent users, works on computers and phones, single currency.

### Users and roles

| Role | What they do | Key permissions |
| --- | --- | --- |
| Admin | Sets up the system, users, locations | Everything, including settings and deleting records |
| Inventory manager | Owns stock accuracy and replenishment | Items, purchasing, adjustments, counts, reports |
| Warehouse staff | Receives, picks, packs, counts | Receive, pick, transfer, count; no cost data |
| Sales / order desk | Creates and tracks customer orders | Sales orders, view stock availability |
| Viewer / accountant | Reads stock and valuation | Read-only reports and exports |

## Product requirements

Each requirement is written from the point of view of the person using the system. Priority: **M** = must have for the first release, **S** = should have, **C** = could have later.

### 1. Products

Goal: everyone can find any product and its key details in seconds.

- **1.1 (M)** As an inventory manager, I can add, edit and retire products with a name, description, category, photo, cost, selling price and the unit it is counted in (each, box, pound, foot), so everyone works from the same product list.
- **1.2 (M)** As any user, I can find a product by name, product code, barcode, category or supplier, so I don't waste time hunting for it.
- **1.3 (S)** As an inventory manager, I can set up products that come in versions, such as sizes or colors, so I know exactly which versions are in stock.
    - Example: a "Classic Tee" in S, M and L and in black and white is one product with 6 versions.
    - Each version has its own code, barcode, stock count and reorder level, so the system knows you're out of Medium Black even with 40 tees in stock.
    - Details the versions share (name, description, category, supplier, price) are entered once.
    - Reports can show the product's total or each version separately.
- **1.4 (S)** As warehouse staff, I can scan a product's barcode instead of typing, and print barcode labels for products that don't have one, so I work faster and make fewer mistakes.
    - A UPC (Universal Product Code) is the standard 12-digit barcode printed on most retail packaging; manufacturers register it, so the same product has the same UPC in every store.
    - Items that already have a UPC can be scanned as-is; items without one (your own products, loose parts) get a barcode label printed by the system.
- **1.5 (S)** As an inventory manager, I can add or update many products at once from a spreadsheet and see which rows had problems, so setup doesn't take days.
- **1.6 (C)** As an inventory manager, I can buy in one unit and sell in another (buy by the case of 12, sell each), so stock counts stay right.

### 2. Stock on hand

Goal: always know how much of each product is where, and how much is free to sell.

- **2.1 (M)** As any user, I can see for each product and location how much is on hand, how much is promised to customers, how much is free to sell, and how much is on its way from suppliers, so I can answer "do we have it?" instantly.
- **2.2 (M)** As an inventory manager, I can see every change to a product's stock (what changed, who, when and why), so I can explain any number; nobody can change a count without leaving a record.
- **2.3 (M)** As an inventory manager, I can correct stock for damage, theft or items found, and I must give a reason, so losses are visible.
- **2.4 (S)** As warehouse staff, I can move stock between locations and see what is in transit, so stock isn't lost between sites.
- **2.5 (S)** As warehouse staff, I can see the exact shelf or bin a product is on, so I find it quickly.
- **2.6 (S)** As an inventory manager, I can track batches and expiry dates, and staff are told to pick the soonest-expiring stock first, so less stock expires on the shelf.
- **2.7 (C)** As an inventory manager, I can track individual units by serial number, for warranties and recalls.

### 3. Buying from suppliers

Goal: reorder on time without running out or over-buying.

- **3.1 (M)** As an inventory manager, I can keep a list of suppliers with contact details, delivery time, payment terms, and what they sell me at what price.
- **3.2 (M)** As an inventory manager, I can create a purchase order, send it, and see whether it is waiting, partly delivered, delivered or cancelled.
- **3.3 (M)** As warehouse staff, I can record a delivery against its purchase order, including partial deliveries, and the stock goes up at the right location.
- **3.4 (M)** As an inventory manager, I can set a minimum level and a reorder amount for each product at each location, and I'm alerted when stock falls to that level.
- **3.5 (S)** As an inventory manager, I get a suggested order per supplier listing everything that is running low, so reordering takes minutes.
- **3.6 (S)** As an inventory manager, I can email a purchase order to the supplier or save it as a PDF.
- **3.7 (C)** As an inventory manager, I can send faulty goods back to a supplier and the stock goes down.

### 4. Selling to customers

Goal: never promise stock we don't have, and ship orders correctly.

- **4.1 (M)** As order desk staff, I can keep customer details, create orders, and see each order's status: draft, confirmed, picked, shipped, delivered or cancelled.
- **4.2 (M)** As order desk staff, when I confirm an order its items are set aside for that customer; when it ships, stock goes down; if it is cancelled, the items are free to sell again.
- **4.3 (M)** As order desk staff, I'm stopped or warned when an order asks for more than we have free; the business chooses whether to block, warn, or take the order and fill it later.
- **4.4 (S)** As warehouse staff, I get a pick list sorted by where items are stored, and a packing slip for the box.
- **4.5 (S)** As order desk staff, I can process customer returns and choose whether items go back on the shelf or are written off.
- **4.6 (C)** As order desk staff, I can ship part of an order now and track what is still owed.

### 5. Counting stock

Goal: the numbers in the system match what is on the shelves.

- **5.1 (M)** As an inventory manager, I can run a full stock count: staff enter what they counted, I review the differences, and I approve the corrections.
- **5.2 (S)** As an inventory manager, I can schedule smaller rolling counts by category, location, or the most valuable and fastest-moving products, so I never have to shut down for a full count.
- **5.3 (S)** As warehouse staff, I can count on my phone and scan barcodes with its camera.

### 6. Alerts

Goal: problems reach me before customers notice them.

- **6.1 (M)** As an inventory manager, I see the products that are low or out of stock as soon as I open the system.
- **6.2 (S)** As an inventory manager, I get a daily email of low stock, late supplier deliveries and stock about to expire.

### 7. Reports

Goal: see the health of the inventory and make better buying decisions.

- **7.1 (M)** As an inventory manager, I can see stock on hand by product and location and download it as a spreadsheet.
- **7.2 (M)** As an accountant, I can see the total value of inventory by product, category and location.
- **7.3 (M)** As an inventory manager, I can look through a product's stock history, filtered by date, type of change and person.
- **7.4 (S)** As an inventory manager, I can see how fast each product sells, how many days of stock are left, which products haven't sold in a set number of days, and which products matter most by value.
- **7.5 (S)** As an inventory manager, I see a summary screen with total inventory value, number of low-stock products, open purchase orders and open customer orders.

### 8. Accounts and settings

Goal: the right people see and do the right things.

- **8.1 (M)** As any user, I sign in with my own account and can reset a forgotten password; what I can see and do depends on my role (see Users and roles).
- **8.2 (M)** As an admin, I can limit people to the locations they work at.
- **8.3 (S)** As an admin, I can set company details, reasons for stock corrections, units of measure, and how order numbers look.
- **8.4 (C)** As any user, I can sign in with my Google or Microsoft work account.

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
- How many locations, products and users at launch, and in 3 years?
- Is the system internal only, or does it need to sync with an existing store or accounting tool on day one?
- Is offline use needed in warehouses with poor signal?
- How should inventory be valued: at average purchase cost, or oldest stock sold first? Check with your accountant.
