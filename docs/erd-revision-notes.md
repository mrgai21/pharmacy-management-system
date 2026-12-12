# ERD revision notes

The team's ERD (`Pharmacy ERD`, thirty tables) is the schema of this backend. Three things came up
while building against it. None of them was changed in Drive; they are listed here so the ERD can be
revised deliberately.

## 1. Added: prescription-only medicines (requested by Mohamed, 12 Dec 2026)

The requirement: scheduled medicines (الأدوية اللي بتنزل جدول) cannot be sold without a prescription.

Implemented in code:

- `Items.RequiresPrescription` — `bit NOT NULL DEFAULT 0`. Flag on the item.
- New table `Prescriptions`:

  | Column | Type | Notes |
  | --- | --- | --- |
  | `PrescriptionId` | int, PK | |
  | `ItemId` | int, FK → Items | the scheduled medicine it dispenses |
  | `customerId` | int, FK → Customers | the patient it belongs to |
  | `PrescriptionImagePath` | nvarchar(400) | path in file storage, never the bytes |
  | `PatientIdCardImagePath` | nvarchar(400), null | path of the identity card image |
  | `PatientIdCardNumber` | nvarchar(60), null | number typed from the card |
  | `DispensedByUserId` | int, FK → AppUsers | who dispensed it |
  | `DispensedAt` | datetime2 | when |
  | `Notes` | nvarchar(1000), null | free text |
- `SalesInvoiceItems.PrescriptionId` — int null, FK → Prescriptions, unique where not null: one
  prescription can be used on one sale line only.

The rule lives in two places so it cannot be forgotten: `PrescriptionPolicy.ValidateLine` (called by
the point-of-sale slice for every line, returns a validation problem naming the line) and
`SalesInvoiceItem.EnsureDispensable()` (the domain method that throws
`PrescriptionRequiredException`). Unit tests cover both.

**For the ERD:** add the `RequiresPrescription` column to `Items` and the `Prescriptions` table with
the relationships above. Consider whether the prescription should also carry a date and a doctor
name — the current requirement did not ask for them.

## 2. Missing: minimum stock level (blocks US-11 low-stock alerts)

US-11 needs "a minimum stock threshold for each product", and FR-3.2 wants a shortage list. The ERD
has no column for it on `Items` (and no shortage-threshold table). Low-stock alerts cannot be built
correctly until it exists.

Suggested: `Items.MinStockLevel decimal(18,3) NULL`, in base units, optionally per branch later.

## 3. Missing: a capsule unit

`ItemUnit` has `قرص` (tablet) but no `كبسولة` (capsule). Capsule items currently fall back to `وحدة`
(unit), which reads badly on receipts and reports. Either add `Capsule` to the enum or confirm that
capsules are always counted as `وحدة`.

## Also worth a decision

- `Items.category` / `subCategory` are a fixed enum with 17 categories and 78 sub-categories. Adding a
  category means a code change and a migration; if the pharmacy expects to manage categories itself,
  a lookup table would fit better.
- `Monograph` in the ERD lists 24 columns; the class diagram lists 11 text fields. The entity follows
  the class diagram. If the ERD's extra columns are Arabic versions of the same fields, they need to
  be named.
- Table names are normalised to plural in the database (`Company` → `Companies`, `Items` stays
  `Items`). Column names are kept exactly as drawn.
