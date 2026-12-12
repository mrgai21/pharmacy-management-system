# Domain model

Thirty entities, one per ERD table, in `backend/src/Pharmacy.Domain/Entities`. Column names in the
database follow the ERD; table names are normalised to plural.

| Entity | Table | ERD table | Key relationships |
| --- | --- | --- | --- |
| `Company` | Companies | Company | has many Items |
| `Item` | Items | Items | belongs to Company; many ActiveIngredients; many Stock batches |
| `ActiveIngredient` | ActiveIngredients | Active Ingredient | used by many Items |
| `ItemActiveIngredient` | ItemActiveIngredients | ItemActiveIngredient | join, composite key |
| `Supplier` | Suppliers | Suppliers | has many PurchaseInvoices |
| `PurchaseInvoice` | PurchaseInvoices | PurchaseInvoice | Supplier, AppUser, Branch; many lines |
| `PurchaseInvoiceItem` | PurchaseInvoiceItems | PurchaseInvoiceItem | creates one InventoryStock batch |
| `InventoryStock` | InventoryStocks | InventoryStock | Item, Branch, optional purchase line or general-return line |
| `SalesInvoiceItemStock` | SalesInvoiceItemStocks | SalesInvoiceItemStock | join: which batch a sold quantity came from |
| `SalesInvoiceItem` | SalesInvoiceItems | SalesInvoiceItem | belongs to SalesInvoice; optional Prescription |
| `SalesInvoice` | SalesInvoices | SalesInvoice | Customer (optional), Shift, AppUser, Branch |
| `Customer` | Customers | Customers | many SalesInvoices, Conditions, MedicationPlans, Prescriptions |
| `SalesReturn` | SalesReturns | SalesReturn | original SalesInvoice, AppUser, Shift |
| `SalesReturnItem` | SalesReturnItems | SalesReturnItem | SalesInvoiceItem + InventoryStock |
| `GeneralReturn` | GeneralReturns | GeneralReturn | AppUser, Shift, optional exchange SalesInvoice |
| `GeneralReturnItem` | GeneralReturnItems | GeneralReturnItem | Item; may create an InventoryStock batch |
| `ShortageItem` | ShortageItems | ShortageItem | Item, AppUser |
| `CashDrawerTransaction` | CashDrawerTransactions | CashDrawerTransaction | Shift |
| `CustomerCondition` | CustomerConditions | CustomerCondition | Customer |
| `MedicationPlan` | MedicationPlans | MedicationPlan | Customer, Item, AppUser, optional SalesInvoiceItem |
| `Branch` | Branches | Branch | Employees, Stock, invoices |
| `Employee` | Employees | Employee | Branch; optional AppUser |
| `AppUser` | AppUsers | AppUser | optional Employee; many UserPermissions |
| `Permission` | Permissions | Permission | many UserPermissions |
| `UserPermission` | UserPermissions | UserPermission | join, composite key |
| `Setting` | Settings | Setting | key/value |
| `Shift` | Shifts | Shift | opened by and handed over to AppUsers |
| `Disease` | Diseases | Disease | many DiseaseMonographs |
| `DiseaseMonograph` | DiseaseMonographs | DiseaseMonograph | Disease + Monograph, dose and method |
| `Monograph` | Monographs | Monograph | many DiseaseMonographs |
| `Prescription` | Prescriptions | *(added — see erd-revision-notes)* | Item, Customer, AppUser |

## Rules that live in the domain

- `SalesInvoiceItem.IsDispensable` / `EnsureDispensable()` — a line whose item requires a prescription
  cannot be dispensed without a prescription for that same item.
- Enums carry their Arabic labels (`ToArabic()`), so the API and the UI never keep a second copy of
  the team's lists.
- Quantities are `decimal(18,3)` in the item's base unit; money is `decimal(18,2)` (costs `18,4`).

## Enums and their values

| Enum | Values |
| --- | --- |
| `ItemCategory` | 17 values, from the class diagram |
| `ItemSubCategory` | 78 values, from the class diagram |
| `ItemUnit` | 18 values (`أصول`, `علبة`, `شريط`, `قرص`, ...) |
| `UsageMethod` | 15 values |
| `ItemOrigin` | 6 values |
| `PurchaseInvoiceStatus` | Draft (غير مكتمل), Completed, Cancelled |
| `PaymentType` | Cash, Visa, HomeDelivery, Credit (آجل) |
| `SalesInvoiceStatus` | Completed, PartiallyReturned, Returned, Cancelled |
| `CashDrawerTransactionType` | Sale, Refund, Expense, Deposit, Withdrawal, Handover |
| `ChronicDisease` | Dm, Htn, Ihd, Chf, Af, Ckd, Cld, CopdAsthma, PostCovid, HypoHyperThyroidism, OldCvs (the diseases on the Community Pharmacy Follow Up Sheet) |
| `DoseUnit` | Tablet, Capsule, Milliliter, Drop, Puff, Sachet, Gram, Unit, Injection |
| `UserRole` | Administrator, Pharmacist, Cashier, Supervisor |

The class diagram left five enums empty (`SalesInvoiceStatus`, `CashDrawerTransactionType`,
`ChronicCondition`, `DoseUnit`, `UserRole`); their values above are a proposal that follows the user
stories, and the team should confirm them.

`ChronicCondition` was replaced by `ChronicDisease`, whose values come from the clinic's follow-up
sheet. The pharmacist ticks the diseases a patient has while registering or editing the patient; the
patient never fills this in. The table keeps its ERD name and column (`CustomerConditions`,
`ChronicCondition`), so the database still matches the ERD while the C# type carries the new name.
The rest of the follow-up sheet (visits, labs, notes) is deliberately not modelled yet.
