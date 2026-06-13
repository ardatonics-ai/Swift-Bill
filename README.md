# SwiftBill

SwiftBill is a lightweight, offline-first GST-compliant billing and business management application built using C#, WinForms, SQLite, and a modern HTML/JavaScript interface.

It combines the simplicity of a desktop application with the flexibility of web technologies while remaining suitable for low-resource environments.

---

# Features

## Billing

- GST Inclusive Billing
- Financial Year based Bill Numbering
- Product Auto Suggest Search
- Customer Name & Phone Tracking
- Bill Search & Invoice Editing
- Soft Delete & Restore Bills
- Invoice Preview & Reprint
- GST Breakup Calculation
- Keyboard Friendly POS Workflow

## Product Management

- Categories
- GST Slabs
- UOM Management
- Product Master
- Active / Inactive Products

## Financial Years

- Multiple Financial Years
- Active Financial Year Selection
- Year-wise Bill Sequencing

## User Management

- User Login
- Password Change
- Administrator Controls
- Role Based Permissions

## Reports

- Daily Sales
- Monthly Sales
- Date Range Reports
- GST Summary Reports
- Sales Statements

## Printing

- A4 Invoice Printing
- Thermal Receipt Printing
- PDF Preview
- Reprint Support

## Firm Settings

- Firm Information
- GST Details
- Greetings & Wishes
- Promotional Offers
- Advertisement Messages
- Billing Behaviour Configuration

---

# Technology Stack

## Backend

- C#
- .NET Framework 4.8
- WinForms
- HttpListener
- SQLite
- Newtonsoft.Json

## Frontend

- HTML5
- JavaScript
- Bootstrap 5
- Bootswatch Slate Theme

## Printing

- iTextSharp
- PdfiumViewer

---

# Architecture

```text
WinForms Shell
      │
      ▼
Local Web UI
(HTML + JavaScript)
      │
      ▼
Local HTTP API
(HttpListener)
      │
      ▼
SQLite Database
```

---

# Project Structure

```text
Swift-Bill
│
├── Api
│   ├── Handlers
│   │   ├── AuthHandler.cs
│   │   ├── BillingHandler.cs
│   │   ├── BillSearchHandler.cs
│   │   ├── ProductsHandler.cs
│   │   ├── ReportsHandler.cs
│   │   ├── SettingsHandler.cs
│   │   └── ...
│   │
│   └── ApiServer.cs
│
├── Database
│   ├── DbConfig.cs
│   └── Scripts
│
├── Services
│   ├── ReceiptPrinter.cs
│   ├── InvoicePrinter.cs
│   └── PdfPreview.cs
│
├── localweb
│   ├── auth
│   ├── billing
│   ├── products
│   ├── reports
│   ├── settings
│   ├── users
│   │
│   ├── js
│   │   ├── app.js
│   │   ├── core.js
│   │   ├── billing.js
│   │   ├── settings.js
│   │   └── ...
│   │
│   └── css
│
└── SwiftBill.exe
```

---

# Installation

## Minimum Requirements

- Windows 7 SP1
- .NET Framework 4.8
- 4 GB RAM
- Dual Core Processor
- 1 GB Free Disk Space

## Recommended

- Windows 10 / Windows 11
- 8 GB RAM
- SSD Storage

---

# Default Login

```text
Username : admin
Password : admin
```

Change the administrator password immediately after installation.

---

# User Roles

## Administrator

Can manage:

- Users
- Products
- Categories
- GST Slabs
- Financial Years
- Reports
- Firm Settings

## Billing Operator

Can access only the modules permitted through the permissions system.

---

# Settings Architecture

SwiftBill uses a centralized settings architecture.

```text
Database
    │
    ▼
Core.firmSettings
    │
    ▼
Billing
Reports
Printing
Other Modules
```

Settings are loaded once into `Core.firmSettings` and consumed by modules.

Modules should never directly access settings tables.

---

# Permission Architecture

```text
Database
    │
    ▼
Core.permissions
    │
    ▼
Modules
```

Permissions are managed centrally and consumed by modules through Core.

Examples:

```text
billing.view
billing.create
billing.edit
billing.delete
billing.print

reports.view

users.manage

settings.manage
```

---

# Current Workflow

## Login

```text
Login
    │
    ▼
Load Permissions
    │
    ▼
Load Firm Settings
    │
    ▼
Load Dashboard
```

## Billing

```text
Billing Form
    │
    ▼
Add Items
    │
    ▼
GST Calculation
    │
    ▼
Save Bill
    │
    ▼
Preview / Print
```

## Bill Search

```text
Search Bills
    │
    ▼
Edit Invoice
    │
    ▼
Recalculate Totals
    │
    ▼
Save Changes
```

---

# Planned Enhancements

## Barcode Billing

- Barcode Scan Only
- Barcode Generation
- Product Barcode Management

## Inventory

- Optional Inventory Tracking
- Purchase Entry
- Stock Movement Reports

## Accounting

- Purchase Register
- Sales Register
- Ledger Accounts
- Cash Book
- Bank Book
- GST Statements

## Business Profiles

- Retail
- Grocery
- Bakery
- Pharmacy
- Academy
- Service Business

---

# Design Principles

SwiftBill is designed to be:

- Offline First
- Fast on Low-End Hardware
- GST Compliant
- Modular
- Extensible
- Easy to Deploy
- Suitable for Retail and Service Businesses

---

# Repository

Repository:

https://github.com/ardatonics-ai/Swift-Bill

Development Branch:

Verify-Wrokflow

---

# Author

Ardatonics AI

SwiftBill – Lightweight GST Billing & Business Management Platform.
