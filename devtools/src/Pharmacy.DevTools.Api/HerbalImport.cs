using System.Globalization;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Pharmacy.Domain.Entities;
using Pharmacy.Domain.Enums;
using Pharmacy.Infrastructure.Persistence;

namespace Pharmacy.DevTools.Api;

/// <summary>One problem in the uploaded file, at the line that carries it.</summary>
public sealed record ImportProblem(int Line, string Path, string Message);

/// <summary>What the file holds, whether it can be loaded, and what would be written.</summary>
public sealed record ImportPreview(
    int SchemaVersion,
    int Diseases,
    int NewDiseases,
    int Herbs,
    int NewHerbs,
    int Uses,
    int Items,
    int NewItems,
    IReadOnlyList<ImportProblem> Problems,
    IReadOnlyList<HerbPreview> Rows)
{
    public bool CanImport => Problems.Count == 0;
}

public sealed record HerbPreview(int Line, string NameAr, string ScientificName, bool Exists, int Uses, bool CreatesItem);

public sealed record ImportResult(
    int DiseasesWritten,
    int HerbsWritten,
    int UsesWritten,
    int ItemsWritten,
    IReadOnlyList<string> Notes);

/// <summary>
/// Reads a herbal data file and writes it into the pharmacy database: the diseases, the monographs with
/// their doses per disease, and optionally the shelf item for each herb. The shape is documented in
/// devtools/README.md and shown in devtools/sample-herbs.json.
/// </summary>
public sealed class HerbalImport
{
    public const int SupportedSchemaVersion = 1;

    private readonly PharmacyDbContext _db;

    public HerbalImport(PharmacyDbContext db) => _db = db;

    /// <summary>Parses and validates the file without writing anything.</summary>
    public async Task<(ImportPreview Preview, HerbalFile? File, Dictionary<string, int> Lines)> ReadAsync(
        byte[] utf8,
        CancellationToken cancellationToken)
    {
        var problems = new List<ImportProblem>();
        var lines = JsonLines.ForArrayEntries(utf8, "diseases", "herbs");

        JsonDocument document;

        try
        {
            document = JsonDocument.Parse(utf8, new JsonDocumentOptions { CommentHandling = JsonCommentHandling.Skip });
        }
        catch (JsonException exception)
        {
            var line = (int)(exception.LineNumber ?? 0) + 1;
            problems.Add(new ImportProblem(line, "$", $"الملف ليس JSON صالحاً: {exception.Message}"));

            return (new ImportPreview(0, 0, 0, 0, 0, 0, 0, 0, problems, []), null, lines);
        }

        using (document)
        {
            var root = document.RootElement;
            var schemaVersion = ReadSchemaVersion(root, problems);

            var diseases = ReadDiseases(root, lines, problems);
            var herbs = ReadHerbs(root, lines, problems);

            var knownDiseases = await _db.Diseases.Select(disease => disease.NameAr).ToListAsync(cancellationToken);
            var diseaseNames = new HashSet<string>(knownDiseases, StringComparer.Ordinal);

            foreach (var disease in diseases.Where(disease => !diseaseNames.Contains(disease.NameAr)))
            {
                diseaseNames.Add(disease.NameAr);
            }

            foreach (var herb in herbs)
            {
                foreach (var use in herb.Uses.Where(use => !diseaseNames.Contains(use.Disease)))
                {
                    problems.Add(new ImportProblem(
                        use.Line,
                        $"herbs[{herb.Index}].uses",
                        $"المرض \"{use.Disease}\" غير معروف: أضفه إلى قائمة diseases في الملف."));
                }
            }

            var existingHerbs = await _db.Monographs
                .Select(monograph => monograph.ScientificName)
                .ToListAsync(cancellationToken);

            var herbNames = new HashSet<string>(existingHerbs, StringComparer.OrdinalIgnoreCase);

            var existingCodes = await _db.Items
                .Select(item => item.Code)
                .ToListAsync(cancellationToken);

            var codes = new HashSet<string>(existingCodes, StringComparer.OrdinalIgnoreCase);
            var itemNames = new HashSet<string>(
                await _db.Items.Select(item => item.NameAr).ToListAsync(cancellationToken),
                StringComparer.Ordinal);

            var rows = new List<HerbPreview>();

            foreach (var herb in herbs)
            {
                var createsItem = herb.Item is not null
                    && !itemNames.Contains(herb.Item.NameAr)
                    && (herb.Item.Code is null || !codes.Contains(herb.Item.Code));

                if (createsItem && herb.Item!.Code is not null)
                {
                    codes.Add(herb.Item.Code);
                }

                rows.Add(new HerbPreview(
                    herb.Line,
                    herb.NameAr,
                    herb.ScientificName,
                    herbNames.Contains(herb.ScientificName),
                    herb.Uses.Count,
                    createsItem));
            }

            var preview = new ImportPreview(
                schemaVersion,
                diseases.Count,
                diseases.Count(disease => !knownDiseases.Contains(disease.NameAr, StringComparer.Ordinal)),
                herbs.Count,
                herbs.Count(herb => !herbNames.Contains(herb.ScientificName)),
                herbs.Sum(herb => herb.Uses.Count),
                herbs.Count(herb => herb.Item is not null),
                rows.Count(row => row.CreatesItem),
                problems,
                rows);

            var file = new HerbalFile(schemaVersion, diseases, herbs);

            return (preview, file, lines);
        }
    }

    /// <summary>Writes a file that passed validation. Everything happens in one transaction.</summary>
    public async Task<ImportResult> ApplyAsync(HerbalFile file, CancellationToken cancellationToken)
    {
        var notes = new List<string>();
        var diseasesWritten = 0;
        var herbsWritten = 0;
        var usesWritten = 0;
        var itemsWritten = 0;

        // The in-memory provider has no transactions; the relational ones get one for the whole load.
        await using var transaction = _db.Database.IsRelational()
            ? await _db.Database.BeginTransactionAsync(cancellationToken)
            : null;

        var diseaseRows = await _db.Diseases.ToListAsync(cancellationToken);

        foreach (var disease in file.Diseases)
        {
            if (diseaseRows.Any(row => row.NameAr == disease.NameAr))
            {
                continue;
            }

            var entity = new Disease { NameAr = disease.NameAr, NameEn = disease.NameEn };
            _db.Diseases.Add(entity);
            diseaseRows.Add(entity);
            diseasesWritten++;
        }

        await _db.SaveChangesAsync(cancellationToken);

        var branch = await _db.Branches.OrderBy(row => row.Id).FirstOrDefaultAsync(cancellationToken);

        foreach (var herb in file.Herbs)
        {
            var monograph = await _db.Monographs
                .Include(row => row.Diseases)
                .FirstOrDefaultAsync(row => row.ScientificName == herb.ScientificName, cancellationToken);

            if (monograph is null)
            {
                monograph = new Monograph { ScientificName = herb.ScientificName };
                _db.Monographs.Add(monograph);
            }
            else
            {
                notes.Add($"تم تحديث بطاقة \"{herb.NameAr}\" الموجودة.");
            }

            monograph.NameAr = herb.NameAr;
            monograph.NameEn = herb.NameEn;
            monograph.ChemicalConstituents = herb.Constituents;
            monograph.Contraindications = herb.Contraindications;
            monograph.Warnings = herb.Warnings;
            monograph.Interactions = herb.Interactions;
            monograph.FertilityPregnancyLactation = herb.Pregnancy;
            monograph.DrivingMachines = herb.Driving;
            monograph.UndesirableEffects = herb.SideEffects;
            monograph.Overdose = herb.Overdose;

            await _db.SaveChangesAsync(cancellationToken);
            herbsWritten++;

            foreach (var use in herb.Uses)
            {
                var disease = diseaseRows.First(row => row.NameAr == use.Disease);
                var link = monograph.Diseases.FirstOrDefault(row => row.DiseaseId == disease.Id);

                if (link is null)
                {
                    link = new DiseaseMonograph { DiseaseId = disease.Id, MonographId = monograph.Id };
                    monograph.Diseases.Add(link);
                }

                link.Dose = use.Dose;
                link.MethodOfUse = use.MethodOfUse;
                usesWritten++;
            }

            await _db.SaveChangesAsync(cancellationToken);

            if (herb.Item is null)
            {
                continue;
            }

            var exists = await _db.Items.AnyAsync(
                row => row.NameAr == herb.Item.NameAr || (herb.Item.Code != null && row.Code == herb.Item.Code),
                cancellationToken);

            if (exists)
            {
                notes.Add($"الصنف \"{herb.Item.NameAr}\" موجود بالفعل ولم يتكرر.");
                continue;
            }

            var item = new Item
            {
                Code = herb.Item.Code ?? NextCode(await _db.Items.MaxAsync(row => (int?)row.Id, cancellationToken) ?? 0),
                NameAr = herb.Item.NameAr,
                NameEn = herb.Item.NameEn,
                Barcode = herb.Item.Barcode,
                Category = ItemCategory.Herbs,
                SubCategory = ItemSubCategory.DriedHerbs,
                UsageMethod = UsageMethod.Oral,
                Origin = ItemOrigin.Local,
                MaxUnit = ItemUnit.BaseUnit,
                MidUnit = ItemUnit.BaseUnit,
                MinUnit = ItemUnit.BaseUnit,
                MaxToMidAmount = 1,
                MidToMinAmount = 1,
                MinStockLevel = herb.Item.MinStockLevel
            };

            _db.Items.Add(item);
            await _db.SaveChangesAsync(cancellationToken);
            itemsWritten++;

            if (herb.Item.Quantity > 0 && branch is not null)
            {
                _db.InventoryStocks.Add(new InventoryStock
                {
                    ItemId = item.Id,
                    BranchId = branch.Id,
                    Batch = herb.Item.Batch,
                    ExpDate = herb.Item.ExpDate ?? DateTime.UtcNow.AddYears(2),
                    Quantity = herb.Item.Quantity ?? 0,
                    CostPerBaseUnit = herb.Item.CostPerUnit ?? 0
                });

                await _db.SaveChangesAsync(cancellationToken);
            }
            else if (herb.Item.Quantity > 0)
            {
                notes.Add($"أُضيف الصنف \"{herb.Item.NameAr}\" بدون دفعة مخزون: لا يوجد فرع في قاعدة البيانات.");
            }
        }

        if (transaction is not null)
        {
            await transaction.CommitAsync(cancellationToken);
        }

        return new ImportResult(diseasesWritten, herbsWritten, usesWritten, itemsWritten, notes);
    }

    private static string NextCode(int highestId) => $"HRB-{highestId + 1:D4}";

    private static int ReadSchemaVersion(JsonElement root, List<ImportProblem> problems)
    {
        if (!root.TryGetProperty("schemaVersion", out var version) || version.ValueKind != JsonValueKind.Number)
        {
            problems.Add(new ImportProblem(1, "schemaVersion", "الملف لا يحدد schemaVersion (المتوقع 1)."));
            return 0;
        }

        var value = version.GetInt32();

        if (value != SupportedSchemaVersion)
        {
            problems.Add(new ImportProblem(
                1,
                "schemaVersion",
                $"إصدار الملف {value} غير مدعوم؛ هذه الأداة تقرأ الإصدار {SupportedSchemaVersion}."));
        }

        return value;
    }

    private static List<DiseaseEntry> ReadDiseases(
        JsonElement root,
        Dictionary<string, int> lines,
        List<ImportProblem> problems)
    {
        var result = new List<DiseaseEntry>();

        if (!root.TryGetProperty("diseases", out var array) || array.ValueKind != JsonValueKind.Array)
        {
            problems.Add(new ImportProblem(1, "diseases", "لا توجد قائمة diseases في الملف."));
            return result;
        }

        var index = 0;

        foreach (var entry in array.EnumerateArray())
        {
            var line = LineOf(lines, $"diseases[{index}]");
            var nameAr = Required(entry, "nameAr", $"diseases[{index}]", line, problems);

            if (nameAr is null)
            {
                index++;
                continue;
            }

            result.Add(new DiseaseEntry(nameAr, Optional(entry, "nameEn"), line));
            index++;
        }

        return result;
    }

    private static List<HerbEntry> ReadHerbs(
        JsonElement root,
        Dictionary<string, int> lines,
        List<ImportProblem> problems)
    {
        var result = new List<HerbEntry>();

        if (!root.TryGetProperty("herbs", out var array) || array.ValueKind != JsonValueKind.Array)
        {
            problems.Add(new ImportProblem(1, "herbs", "لا توجد قائمة herbs في الملف."));
            return result;
        }

        var index = 0;

        foreach (var entry in array.EnumerateArray())
        {
            var path = $"herbs[{index}]";
            var line = LineOf(lines, path);

            var nameAr = Required(entry, "nameAr", path, line, problems);
            var scientificName = Required(entry, "scientificName", path, line, problems);

            var uses = new List<UseEntry>();

            if (entry.TryGetProperty("uses", out var useArray) && useArray.ValueKind == JsonValueKind.Array)
            {
                var useIndex = 0;

                foreach (var use in useArray.EnumerateArray())
                {
                    var disease = Required(use, "disease", $"{path}.uses[{useIndex}]", line, problems);

                    if (disease is not null)
                    {
                        uses.Add(new UseEntry(disease, Optional(use, "dose"), Optional(use, "methodOfUse"), line));
                    }

                    useIndex++;
                }
            }
            else if (entry.TryGetProperty("uses", out _))
            {
                problems.Add(new ImportProblem(line, $"{path}.uses", "uses يجب أن تكون قائمة."));
            }

            ItemEntry? item = null;

            if (entry.TryGetProperty("item", out var itemElement) && itemElement.ValueKind == JsonValueKind.Object)
            {
                var itemName = Required(itemElement, "nameAr", $"{path}.item", line, problems);

                if (itemName is not null)
                {
                    item = new ItemEntry(
                        Optional(itemElement, "code"),
                        itemName,
                        Optional(itemElement, "nameEn"),
                        Optional(itemElement, "barcode"),
                        Number(itemElement, "costPerUnit", path, line, problems),
                        Number(itemElement, "quantity", path, line, problems),
                        Optional(itemElement, "batch"),
                        Date(itemElement, "expDate", path, line, problems),
                        (int)(Number(itemElement, "minStockLevel", path, line, problems) ?? 5));
                }
            }

            if (nameAr is not null && scientificName is not null)
            {
                result.Add(new HerbEntry(
                    index,
                    line,
                    nameAr,
                    scientificName,
                    Optional(entry, "nameEn"),
                    Optional(entry, "constituents"),
                    Optional(entry, "contraindications"),
                    Optional(entry, "warnings"),
                    Optional(entry, "interactions"),
                    Optional(entry, "pregnancy"),
                    Optional(entry, "driving"),
                    Optional(entry, "sideEffects"),
                    Optional(entry, "overdose"),
                    uses,
                    item));
            }

            index++;
        }

        return result;
    }

    private static int LineOf(Dictionary<string, int> lines, string path) =>
        lines.TryGetValue(path, out var line) ? line : 0;

    private static string? Required(
        JsonElement entry,
        string property,
        string path,
        int line,
        List<ImportProblem> problems)
    {
        if (!entry.TryGetProperty(property, out var value) || value.ValueKind != JsonValueKind.String)
        {
            problems.Add(new ImportProblem(line, $"{path}.{property}", $"الحقل {property} مطلوب ويجب أن يكون نصاً."));
            return null;
        }

        var text = value.GetString()?.Trim();

        if (string.IsNullOrEmpty(text))
        {
            problems.Add(new ImportProblem(line, $"{path}.{property}", $"الحقل {property} فارغ."));
            return null;
        }

        return text;
    }

    private static string? Optional(JsonElement entry, string property) =>
        entry.TryGetProperty(property, out var value) && value.ValueKind == JsonValueKind.String
            ? value.GetString()
            : null;

    private static decimal? Number(
        JsonElement entry,
        string property,
        string path,
        int line,
        List<ImportProblem> problems)
    {
        if (!entry.TryGetProperty(property, out var value) || value.ValueKind == JsonValueKind.Null)
        {
            return null;
        }

        if (value.ValueKind == JsonValueKind.Number && value.TryGetDecimal(out var number))
        {
            return number;
        }

        problems.Add(new ImportProblem(line, $"{path}.{property}", $"الحقل {property} يجب أن يكون رقماً."));
        return null;
    }

    private static DateTime? Date(
        JsonElement entry,
        string property,
        string path,
        int line,
        List<ImportProblem> problems)
    {
        var text = Optional(entry, property);

        if (text is null)
        {
            return null;
        }

        if (DateTime.TryParse(text, CultureInfo.InvariantCulture, DateTimeStyles.AdjustToUniversal, out var date))
        {
            return date;
        }

        problems.Add(new ImportProblem(line, $"{path}.{property}", $"{property} يجب أن يكون تاريخاً مثل 2027-06-30."));
        return null;
    }
}

public sealed record HerbalFile(int SchemaVersion, IReadOnlyList<DiseaseEntry> Diseases, IReadOnlyList<HerbEntry> Herbs);

public sealed record DiseaseEntry(string NameAr, string? NameEn, int Line);

public sealed record UseEntry(string Disease, string? Dose, string? MethodOfUse, int Line);

public sealed record ItemEntry(
    string? Code,
    string NameAr,
    string? NameEn,
    string? Barcode,
    decimal? CostPerUnit,
    decimal? Quantity,
    string? Batch,
    DateTime? ExpDate,
    int MinStockLevel);

public sealed record HerbEntry(
    int Index,
    int Line,
    string NameAr,
    string ScientificName,
    string? NameEn,
    string? Constituents,
    string? Contraindications,
    string? Warnings,
    string? Interactions,
    string? Pregnancy,
    string? Driving,
    string? SideEffects,
    string? Overdose,
    IReadOnlyList<UseEntry> Uses,
    ItemEntry? Item);
