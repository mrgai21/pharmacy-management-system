# Pharmacy DevTools

A separate developer tool, not part of the pharmacy application. It has its own API and its own single
page on its own port, it is not referenced from the pharmacy UI or its sidebar, and it exists for one
job: loading a JSON file of herbal and disease data into the pharmacy database.

The pharmacy's own backup is SQL Server's `BACKUP DATABASE` / `RESTORE DATABASE`; see
[../docs/api.md](../docs/api.md). This tool does not replace it and cannot restore a pharmacy.

## Run it

```bash
cd devtools/src/Pharmacy.DevTools.Api
dotnet run                       # http://localhost:5300
```

The access key comes from configuration (`DevTools:AccessKey`). In Development it is
`dev-tools-key-change-me`; in production set it, or every API call is refused:

```bash
DevTools__AccessKey='<a long random string>' dotnet run
```

The database is the pharmacy's own: `Database:Provider` (`SqlServer` or `InMemory`) and
`ConnectionStrings:Default`, the same keys the API reads. In Development the tool defaults to the
in-memory provider so it can be tried without a server; point it at SQL Server to load real data.

## What the page does

1. Connect with the access key.
2. Choose a JSON file and press **معاينة** (preview). Nothing is written: the tool validates the file
   and shows the counts, the herbs it would create or update, and every problem with the line number
   that carries it.
3. Press **تحميل إلى قاعدة البيانات** (import). Only a file with no problems is accepted. The write
   happens in one transaction: diseases, monographs, the dose per disease, and the shelf item when the
   file carries one.

Re-running a file is safe: a disease is matched by its Arabic name, a monograph by its scientific name,
and an item by its name or code, so the second run updates instead of duplicating.

## The file

`schemaVersion` must be `1`. `diseases` and `herbs` are required arrays. Every `uses[].disease` must be
in the file's `diseases` list or already in the database, otherwise the row is rejected with its line.

| Field | Required | Notes |
| --- | --- | --- |
| `nameAr` | yes | the herb's Arabic name, shown in the pharmacy's herbal search |
| `scientificName` | yes | the key the tool matches on when the file is loaded again |
| `nameEn` | no | English name, also searched |
| `constituents`, `contraindications`, `warnings`, `interactions`, `pregnancy`, `driving`, `sideEffects`, `overdose` | no | the monograph text, one field per section on the pharmacy screen |
| `uses[]` | no | each: `disease` (required), `dose`, `methodOfUse` |
| `item` | no | the shelf item: `nameAr` (required), `code`, `nameEn`, `barcode`, `costPerUnit`, `quantity`, `batch`, `expDate` (`yyyy-MM-dd`), `minStockLevel` |

When `item` is present and the item does not exist yet, the tool creates it as a herb item
(`Category = Herbs`, `SubCategory = DriedHerbs`) and, when `quantity` is above zero, one stock batch in
the first branch. Without a `code` the tool assigns `HRB-####`.

[sample-herbs.json](sample-herbs.json) is a file that loads as-is.

## Endpoints

| Method | Path | Notes |
| --- | --- | --- |
| GET | `/api/status` | the database provider and how many diseases, monographs and herb items it holds |
| POST | `/api/preview` | multipart `file`: validates and returns counts, rows and problems. Writes nothing |
| POST | `/api/import` | multipart `file`: validates, then writes in one transaction. `400` with the same preview when the file has problems |

Every API call needs the header `X-Dev-Tools-Key: <DevTools:AccessKey>`.
