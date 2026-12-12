# Architecture

## Why Clean Architecture here

The system has to grow module by module (point of sale, purchases, returns, shifts, reports, the
herbal library) without each new module reaching into the database or the controllers. Clean
Architecture gives one place for the rules and one place for the plumbing, and keeps the modules
independent of each other.

```
Pharmacy.Api  ──────────────►  Pharmacy.Infrastructure  ──►  Pharmacy.Application  ──►  Pharmacy.Domain
   (HTTP)                         (EF Core, JWT, files)          (use cases, contracts)      (entities, rules)
```

The dependency rule points inward only. `Pharmacy.Domain` references nothing. `Pharmacy.Application`
references Domain and defines the interfaces Infrastructure implements. The API references both and
only translates HTTP to a use case and a `Result` back to a response.

## Projects

| Project | Holds | Depends on |
| --- | --- | --- |
| `Pharmacy.Domain` | 30 entities (one per ERD table), enums with Arabic labels, `PrescriptionRequiredException`, the `SalesInvoiceItem.EnsureDispensable` rule | nothing |
| `Pharmacy.Application` | one folder per vertical slice, `Result`/`Error`, repository interfaces, `IFileStorage`, `PrescriptionPolicy` | Domain |
| `Pharmacy.Infrastructure` | `PharmacyDbContext`, one `IEntityTypeConfiguration` per entity, repositories, migrations, PBKDF2 hasher, JWT issuer, local file storage, dev seeder | Application |
| `Pharmacy.Api` | controllers, JWT authentication and roles, Swagger, exception middleware, `ICurrentUser` from the request | Application, Infrastructure |

## DTOs, mappings and CQRS

- **DTOs** live in `Pharmacy.Application/DTOs/<Module>/`: `ItemDtos.cs`, `SaleDtos.cs`,
  `ShiftDtos.cs`, `PrescriptionDto.cs`, `StockBatchDto.cs`, `LoginResponse.cs`,
  `ItemReferenceDataDto.cs`. They are records, they are the only thing the API returns, and no
  entity crosses the API boundary.
- **Mappings** live in `Pharmacy.Application/Mappings/`: `ItemMappings`, `StockMappings`,
  `SaleMappings` (which also builds the receipt), `PrescriptionMappings`, `ShiftMappings`. One place
  per aggregate, so the shape of a response is defined once.
- **CQRS**: every slice is a command or a query with exactly one handler, under
  `Features/<Module>/Commands/<Name>/` or `Features/<Module>/Queries/<Name>/`. Writes return the DTO
  the caller needs; reads are projections that never load an entity graph.
- **One entry point**: controllers inject `ISender` and send the command or query. The sender resolves
  the handler (cached reflection), so a controller knows nothing about which handler runs and a slice
  can gain a decorator without touching a controller.

## The vertical slice pattern

A module is one folder under `Pharmacy.Application/Features/<Module>/` and one controller. For Items:

```
Features/Items/
  ItemInput.cs                            what the API accepts, plus the shared validator
  Commands/CreateItem/CreateItemCommand.cs        command
  Commands/CreateItem/CreateItemCommandHandler.cs
  Commands/UpdateItem/...                         update
  Queries/GetItems/GetItemsQuery.cs               query
  Queries/GetItems/GetItemsQueryHandler.cs
  Queries/GetItem/...                             one item
DTOs/Items/ItemDtos.cs                            what the API returns
Mappings/ItemMappings.cs                          entity -> DTO
```

Each handler is a class implementing `IQueryHandler<TQuery, TResponse>` or
`ICommandHandler<TCommand, TResponse>` and returns `Result<T>`: either a value or one `Error`
(validation, not found, conflict, unauthorized, forbidden, failure). Nothing throws for an expected
failure. `ApiControllerBase.FromResult` maps the error type to the HTTP status and an RFC 7807
problem body, so every endpoint answers failures the same way.

To add a module: create the folders, write the command or query and its handler, put the response
record in `DTOs/<Module>/`, put the mapping in `Mappings/`, register the handler in
`Pharmacy.Application/DependencyInjection.cs`, and add a controller action that sends the message
through `ISender` and wraps the result with `FromResult`. No other file changes.

## Rules that must not be forgotten

Three rules live in code that a caller cannot skip, each covered by tests:

- `SalesInvoiceItem.EnsureDispensable()` and `PrescriptionPolicy.ValidateLine` — a prescription-only
  item cannot be sold without a prescription for that same item.
- `FirstExpiryFirstOutAllocator.Allocate` — a sale takes the batch that expires soonest, never an
  expired or empty batch, and a sale that cannot be covered is refused before anything is saved.
- `DiscountPolicy.Validate` — the line discounts and the invoice discount together cannot exceed the
  user's `MaxDiscountPercent`.

## Data access

The application layer never sees EF Core. Handlers use repository interfaces
(`IItemRepository`, `IInventoryStockRepository`, `IPrescriptionRepository`, `IUserRepository`,
`IReferenceDataRepository`) plus `IUnitOfWork.SaveChangesAsync`. Infrastructure implements them with
EF Core. This keeps handlers testable and lets a query move to Dapper or a raw SQL view later
without touching a use case.

## Authentication and authorization

Login verifies a PBKDF2-SHA256 hash (210,000 iterations, per-password salt) and issues a JWT with
the user id, name, role and one `permission` claim per granted permission. Controllers authorize by
role (`[Authorize(Roles = "Administrator,Pharmacist")]`); the `Permission`/`UserPermission` tables and
the `permission` claims are in place for finer checks in the next slices.

Wrong username, wrong password and a deactivated account return the same 401 message, so the
response cannot be used to discover which usernames exist.

## Files

Prescription images and identity card images never enter the database. `IFileStorage` saves them and
returns a relative path, which is what the `Prescriptions` row stores. The current implementation
writes to local disk under `FileStorage:RootPath`, generates the file name itself, and refuses any
path that would escape the root. Swapping in a cloud bucket is a new `IFileStorage` implementation.

## The WhatsApp bridge

A separate service with its own database and its own model, on purpose: the pharmacy system keeps
everything, the bridge keeps only the five fields a reminder needs (patient name, phone, medicine,
dose, next reminder time) plus bookkeeping. It authenticates the pharmacy system with a shared API
key, stores reminders in SQLite, and a background worker sends the due ones through
`IWhatsAppSender`. `MockWhatsAppSender` logs the message; `WhatsAppCloudApiSender` posts to the
WhatsApp Business Cloud API with an approved template, and only starts when its settings exist.

## Decisions worth knowing

- **.NET 11** (`net11.0`) because the brief asked for the latest version. .NET 10 is the LTS line: if
  the team prefers LTS for a year-long project, changing `<TargetFramework>` to `net10.0` and the
  package versions to 10.x is the whole change.
- **Enums are stored as strings** in the database, so the data is readable in SQL and reordering an
  enum cannot silently change stored meanings.
- **Column names follow the ERD** exactly (`Item_id`, `MaxToMid_amount`, ...). Table names are
  normalised to plural; the mapping is in `docs/domain-model.md`.
- **The ERD is the schema, with three documented additions** — see `docs/erd-revision-notes.md`.
