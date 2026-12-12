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

## 2. Added: minimum stock level on Items (agreed 12 Dec 2026, implemented)

US-11 needs "a minimum stock threshold for each product", and FR-3.2 wants a shortage list. The ERD
had no column for it, so low-stock alerts had nothing to compare against.

Implemented: `Items.MinStockLevel int NOT NULL DEFAULT 10`, in the item's base unit, with the
migration `AddMinStockLevelAndCapsuleUnit`. The API returns `minStockLevel` and `isBelowMinStock`
on every item, and the items screen marks a row as below its minimum. Seeded items carry meaningful
values (30 for Amoxil, 20 for Losec, 10 by default).

**For the ERD:** add `MinStockLevel` to `Items`. If the pharmacy wants a threshold per branch rather
than per item, it moves to a small table later; the column is the simple version agreed now.

## 3. Added: a capsule unit (agreed 12 Dec 2026, implemented)

`ItemUnit` had `قرص` (tablet) but no `كبسولة` (capsule), so capsule items fell back to `وحدة`, which
reads badly on receipts and reports.

Implemented: `ItemUnit.Capsule` (`كبسولة`) added to the enum and to the units reference data the API
serves. The unit list carries singular labels only, so there is no separate plural to add; if the
team later wants plurals for printed documents, they belong in the display layer, not in the enum.
The seeded capsule items (Amoxil, Losec) now use `Capsule` as their base unit.

## Also worth a decision

- `Items.category` / `subCategory` are a fixed enum with 17 categories and 78 sub-categories. Adding a
  category means a code change and a migration; if the pharmacy expects to manage categories itself,
  a lookup table would fit better.
- `Monograph` in the ERD lists 24 columns; the class diagram lists 11 text fields. The entity follows
  the class diagram. If the ERD's extra columns are Arabic versions of the same fields, they need to
  be named.
- Table names are normalised to plural in the database (`Company` → `Companies`, `Items` stays
  `Items`). Column names are kept exactly as drawn.
