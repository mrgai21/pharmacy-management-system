# نظام إدارة الصيدلية ومتابعة المرضى — Pharmacy Management & Patient Follow-up System

Graduation project (October 6 University, Faculty of Information Systems and Computer Science,
academic year 2026–2027). This repository is the code foundation: the parts the team will keep
building on, not the finished system.

The requirements, user stories and diagrams live in the team's Drive folder. Nothing here changes
them; where the code deliberately goes beyond the ERD, it is written down in
[docs/erd-revision-notes.md](docs/erd-revision-notes.md).

## What is in the repository

```
backend/            ASP.NET Core 11 API, Clean Architecture (Domain / Application / Infrastructure / Api)
  src/Pharmacy.Domain         30 entities from the ERD, enums with Arabic labels, domain rules
  src/Pharmacy.Application    CQRS slices (Commands/Queries), DTOs/ and Mappings/ folders, Result/Error
  src/Pharmacy.Infrastructure EF Core (SQL Server), repositories, JWT, password hashing, file storage
  src/Pharmacy.Api            controllers, JWT authentication, Swagger, problem-details errors
  tests/Pharmacy.Tests        unit tests, including the prescription-only sale rule
frontend/           React + Vite in plain JavaScript (.js/.jsx), Arabic RTL, follows the team's Figma mockups
whatsapp-bridge/    separate ASP.NET Core service that receives reminders and sends them over WhatsApp
docs/               architecture, domain model, API reference, ERD revision notes, design reference, performance
docker-compose.yml  SQL Server for local development
```

## Prerequisites

- .NET SDK **11.0.101** or later (`global.json` pins it; the project targets `net11.0`)
- Node.js 20+ and npm
- SQL Server (LocalDB on Windows, or the provided Docker container)
- Optional: Docker, for SQL Server on macOS/Linux

## 1. Run the API

```bash
cd backend
dotnet restore
dotnet build
```

Secrets are never committed. The API needs a JWT signing key of at least 32 characters:

```bash
cd src/Pharmacy.Api
dotnet user-secrets init
dotnet user-secrets set "Jwt:SigningKey" "$(openssl rand -base64 48)"
```

Development settings (seed passwords, signing key, database provider) come from
`appsettings.Development.json`, which is git-ignored. Create it from the sample:

```bash
cp src/Pharmacy.Api/appsettings.Development.sample.json src/Pharmacy.Api/appsettings.Development.json
```

### Database

Default is SQL Server LocalDB on Windows:

```bash
cd src/Pharmacy.Api
dotnet ef database update --project ../Pharmacy.Infrastructure
dotnet run
```

On macOS/Linux use the container and point the connection string at it:

```bash
cp .env.example .env          # set SA_PASSWORD
docker compose up -d
export ConnectionStrings__Default="Server=localhost,1433;Database=PharmacyManagementDb;User Id=sa;Password=<same password>;TrustServerCertificate=True"
dotnet run
```

Migrations are applied on startup, and development seed data is inserted when the tables are empty.

- Swagger UI: <http://localhost:5199/swagger>
- Health: <http://localhost:5199/health>

Development users (from the seed, development only):

| User | Password | Role |
| --- | --- | --- |
| admin | Admin@12345 | Administrator |
| pharmacist | Pharmacist@123 | Pharmacist |
| cashier | Cashier@123 | Cashier |
| supervisor | Supervisor@123 | Supervisor |
| pharmacist2 | Pharmacist@123 | Pharmacist (Dokki branch) |

#### What the seed data contains

Every screen has something to show out of the box, and the figures are internally consistent (the
stock left equals what was received minus what was sold):

- 3 branches (الفرع الرئيسي، الدقي، المعادي), 3 suppliers, 6 companies, 10 active ingredients
- 24 items across 8 categories with their unit chains, 5 of them prescription-only
- 4 supplier invoices with 49 stock batches: two batches per line, one expiring within months and
  one further out, plus one batch already expired and one running out this month
- 14 patients with the chronic diseases from the follow-up sheet, some with two or three
- 13 shifts (12 closed over the last two weeks, one open for today) and 39 sales spread over them,
  each with its FEFO stock allocations, prescriptions for the prescription-only lines and the
  cash-drawer movements that go with them
- 2 sales returns and one return without an invoice, plus 2 medication plans, the pharmacy
  settings (including `returns.windowDays`), the permission list for the four roles, and activity-log
  lines for the seeded sales, shifts and returns

The data is generated with a fixed random seed, so every machine gets the same demo pharmacy.

### Running without SQL Server

The API can run on the EF Core in-memory provider, which is what the automated smoke test uses:

```bash
export Database__Provider=InMemory
export Database__SeedOnStartup=true
dotnet run
```

The in-memory provider is for tests and demos only; the SQL Server migration is the real schema.

## 2. Run the frontend

```bash
cd frontend
npm install
cp .env.example .env.local     # VITE_API_URL, defaults to http://localhost:5199
npm run dev                    # http://localhost:5173
npm run build                  # production build
```

Screens: a home dashboard (today's takings, the week's sales, stock warnings, the open shift, top
items, the newest invoices); items list with search and paging, item create/edit, stock batches per
item; the inventory list; the point of sale (shift, cart, payment, confirmation, printable receipt, and a barcode scan that adds the
item straight to the cart without a click);
sales history with filters, summary cards and a sale detail; prescriptions; patients with the
registration and edit form where the pharmacist ticks the chronic diseases; purchase invoices with
the receiving form that puts each line into stock as a batch, and the invoice detail where the selling
price can be corrected after receiving; returns (against an invoice, without an
invoice, and the history of both); the shift and drawer page with the handover form and the shift
history; reports for sales over a period and for the stock; the activity log; the herbal reference (search by disease,
by active ingredient or by name, and read the monograph); medication plans with the reminder button that
sends the dose times to the WhatsApp bridge; the trade-in screen where a patient hands medicines over and
takes others from the shelf in one step, with the balance and a printable slip; and the staff list. The design
language comes from the team's Figma mockups (see
[docs/design-reference.md](docs/design-reference.md)).

## 3. Run the WhatsApp bridge

```bash
cd whatsapp-bridge/src/PharmacyBridge.Api
cp appsettings.Development.sample.json appsettings.Development.json
dotnet run                     # http://localhost:5299, Swagger at /swagger
```

Post a reminder the way the pharmacy system will:

```bash
curl -X POST http://localhost:5299/api/reminders \
  -H 'Content-Type: application/json' \
  -H 'X-Api-Key: dev-bridge-key-change-me-0123456789' \
  -d '{"patientName":"فاطمة عبد الرحمن","phoneNumber":"+201122334455",
       "medicineName":"جلوكوفاج 850 مجم","dose":"قرص واحد",
       "nextReminderTime":"2026-12-12T15:40:00Z","sourceScheduleId":"plan-1"}'
```

With `WhatsApp:Provider` set to `Mock` (the default) the worker writes the message to the log. Set
`WhatsApp:Provider` to `CloudApi` and provide `WhatsApp:PhoneNumberId`, `WhatsApp:AccessToken` and
an approved template name to send for real. No credentials are in the repository.

## Backup and restore

Backups use SQL Server, not an app endpoint. The scheduler-ready Windows runner is
[`scripts/sqlserver/Invoke-PharmacyBackup.ps1`](scripts/sqlserver/Invoke-PharmacyBackup.ps1).
It saves a new checksum backup, verifies it, and logs the path or failure. See [docs/api.md](docs/api.md)
for one-off use, scheduling, and restore checks. Copy verified `.bak` files off the database machine;
copy the pharmacy's `App_Data/uploads` as well, since prescription files are outside the database.

There is also a developer data file (JSON export and import) behind an administrator-only page at
`/dev-tools`, titled "أدوات المطور". It is not linked from the sidebar and is not the pharmacy's backup:
it exists to move data between machines and providers, and it imports into an empty database only.

## Tests

```bash
cd backend
dotnet test        # 61 tests: prescription rule, unit conversion, FEFO allocation, discount limit,
                   # return policy, shift handover, chronic disease list, audit labels, file storage
```

## Status

Built and verified: authentication with four roles; items and inventory end to end; the prescription
record and the prescription-only sale rule; register shifts with opening float and closing report;
point of sale with unit conversion, first-expiry-first-out batch allocation, the cashier's discount
limit, payment and receipt data; sales history with filters and summary cards; patients with the
chronic diseases from the follow-up sheet, recorded by the pharmacist; purchase invoices that bring
stock in as batches; returns against an invoice and without one, with the refund out of the drawer; handing the drawer over
from one employee to the next with the counted cash becoming the next float;
the dashboard; the reminder bridge; and the login, dashboard, items, inventory, POS, sales,
prescriptions, patients, purchases, returns and staff screens.

Not built yet: the herbal search, editing items' prices from the purchase screen, and sending
medication plans from the pharmacy to the bridge.
Each one slots in as another vertical slice; see [docs/architecture.md](docs/architecture.md) for
the pattern.
