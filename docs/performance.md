# Database performance

The till and the sales screen are the hot paths: they are used all day, on modest hardware, while a
queue is waiting. These are the choices made for reads and writes, and why.

## Reads

- **Projections, not entity graphs.** The sales history query projects straight into
  `SalesListRow` (invoice number, date, customer, cashier, line count, total). It never loads the
  invoice with its lines and their items, which is what the previous version did just to count them.
- **`AsNoTracking()` on every read** that does not go on to modify the entity. Only the stock batches
  in a sale and the shift being closed are tracked, because they are updated.
- **One round trip for the summary cards.** Count and total are computed in a single grouped query
  instead of a `CountAsync` followed by a `SumAsync`.
- **Paged everywhere.** Every list endpoint takes `page`/`pageSize`, with the size clamped to 200, so
  a large table can never be pulled in one request.
- **Indexes for the actual filters:**
  - `SalesInvoices`: unique `InvoiceNo`, `InvoiceDate`, `(BranchId, InvoiceDate)`, `ShiftId`, `CustomerId`
  - `SalesInvoiceItems`: `PrescriptionId` unique where not null (one prescription, one sale line)
  - `InventoryStocks`: `(ItemId, BranchId, ExpDate)` and `ExpDate` - the first-expiry-first-out read
  - `Items`: unique `Code`, unique `Barcode` where not null, `NameAr`, `Category`
  - `Customers`: unique `Code`, `Phone`, `FullName`
  - `PurchaseInvoiceItems` and the other foreign keys get their indexes from the FK declarations
- **Enum columns are stored as strings**, so a filtered or sorted read never has to translate a
  number back into a meaning, and the data stays readable in SQL.

## Writes

- **One `SaveChanges` per use case.** A sale writes the invoice, its lines, the batch allocations,
  the stock decrements and the cash-drawer movement in a single transaction. Either all of it lands
  or none of it does.
- **Batches are loaded once per item per sale** and decremented in memory, so two lines for the same
  item cannot both claim the same stock, and the sale does not re-read the same rows.
- **Retry on transient failure.** `EnableRetryOnFailure(3, 5s)` on the SQL Server provider, so a
  dropped connection during a sale is retried instead of failing in the pharmacist's face.
- **Unique indexes carry the invariants** that matter: item code, barcode, invoice number, user name,
  permission key, and the one-prescription-one-line rule.

## What is not done yet

- **No optimistic concurrency token** on `InventoryStocks`. Two cashiers selling the last box at the
  same instant can both pass the availability check; the second write wins. The fix is a `rowversion`
  column and a concurrency check on the stock update, which belongs in the next ERD revision.
- **Invoice numbering** is `count + 1` per day inside the sale transaction. Under heavy parallel load
  the unique index would reject a duplicate and the request would fail; a database sequence would
  remove that.
- **No read replica or caching layer.** Not needed at one pharmacy's volume; the projections and
  indexes are the first step, and a cached reference-data endpoint is the cheap next one.
- **No load test.** The numbers above are design choices, not measurements. A k6 or Bombardier run
  against a seeded database is the honest way to claim a figure.
