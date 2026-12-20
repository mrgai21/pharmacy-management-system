# نظام إدارة الصيدلية — Pharmacy Sales, Purchasing and Stock

Graduation project (October 6 University, Faculty of Information Systems and Computer Science,
academic year 2026–2027).

This branch is four things: **login, the purchase invoice, the sales invoice, and stock**. Nothing else
is in it. Returns, shifts and the cash drawer, reports, the activity log, settings screens, alerts,
the patient side, the reminders and WhatsApp bridge, the herbal reference and the owner's online
dashboard are not part of this branch and no screen, endpoint or entity exists for them.

## What it does

Four things, nothing else:

- **Login.** Users with roles and per-screen permissions; a token in the header on every request.
- **The sales invoice.** A point of sale that takes a barcode scan or a name search, prices the item
  by the unit it is sold in, takes the stock first-expiry-first-out from the batches, refuses a sale
  the stock cannot cover, and prints a receipt. Cash, visa or delivery. **No shift and no cash drawer:
  a sale completes on its own.**
- **The purchase invoice.** Suppliers, the invoice as a draft, posting it (which creates the batches
  and moves the stock), purchase prices and supplier payments.
- **Stock.** Items with their units and barcodes, the batches on the shelf with expiry dates, stock
  adjustments, and the stock screens that list the medicines and their quantities.

## Layout

```
backend/            ASP.NET Core 11 API, Clean Architecture
  src/Pharmacy.Domain          entities, enums with Arabic labels, domain rules
  src/Pharmacy.Application     CQRS slices (Commands/Queries), DTOs/, Mappings/
  src/Pharmacy.Infrastructure  EF Core (SQL Server), repositories, JWT, password hashing, file storage
  src/Pharmacy.Api             controllers, JWT authentication, Swagger, problem-details errors
  tests/Pharmacy.Tests         unit tests for the pricing, refund, shift and stock rules
frontend/           React + Vite in plain JavaScript (.jsx), Arabic RTL
```

## Prerequisites

- .NET SDK **11.0.101** or later (`global.json` pins it; the project targets `net11.0`)
- Node.js 20+ and npm
- SQL Server (LocalDB on Windows, or any SQL Server instance)

## Run it

```bash
# API — applies the migrations itself on startup
cd backend
dotnet run --project src/Pharmacy.Api

# frontend
cd frontend
npm install
npm run dev
```

The API reads `ConnectionStrings:Default` from `src/Pharmacy.Api/appsettings.json`
(LocalDB and `PharmacyManagementDb` by default). For local work, copy
`appsettings.Development.sample.json` to `appsettings.Development.json` and set the JWT signing key;
seeded demo users are `admin`, `pharmacist`, `pharmacist2`, `cashier` and `supervisor`.

To create or upgrade the database by hand instead of letting the app do it:

```bash
cd backend
dotnet ef database update --project src/Pharmacy.Infrastructure --startup-project src/Pharmacy.Api \
  --connection "Server=(localdb)\MSSQLLocalDB;Database=PharmacyDemoDb;Trusted_Connection=True;TrustServerCertificate=True"
```

## Tests

```bash
cd backend
dotnet test
```

```bash
cd frontend
npm run build
```
