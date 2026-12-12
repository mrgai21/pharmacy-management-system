using Microsoft.EntityFrameworkCore;
using Pharmacy.Application.Common.Abstractions;
using Pharmacy.Application.DTOs.Herbs;
using Pharmacy.Application.Features.Herbs;
using Pharmacy.Domain.Enums;

namespace Pharmacy.Infrastructure.Persistence.Repositories;

public sealed class HerbRepository : IHerbRepository
{
    private readonly PharmacyDbContext _db;

    public HerbRepository(PharmacyDbContext db) => _db = db;

    public async Task<IReadOnlyList<HerbSummaryDto>> SearchAsync(
        string? term,
        int take,
        CancellationToken cancellationToken)
    {
        var monographs = await _db.Monographs
            .AsNoTracking()
            .Include(monograph => monograph.Diseases)
                .ThenInclude(link => link.Disease)
            .OrderBy(monograph => monograph.NameAr)
            .ToListAsync(cancellationToken);

        var inStock = await GetStockedHerbNamesAsync(cancellationToken);
        var normalizedTerm = ArabicText.Normalize(term);

        var results = monographs
            .Select(monograph => new
            {
                Monograph = monograph,
                MatchedDiseases = monograph.Diseases
                    .Where(link => normalizedTerm.Length == 0 ||
                                   ArabicText.Contains(link.Disease.NameAr, term) ||
                                   ArabicText.Contains(link.Disease.NameEn, term))
                    .Select(link => link.Disease)
                    .ToList()
            })
            .Where(row =>
                normalizedTerm.Length == 0 ||
                ArabicText.Contains(row.Monograph.NameAr, term) ||
                ArabicText.Contains(row.Monograph.NameEn, term) ||
                ArabicText.Contains(row.Monograph.ScientificName, term) ||
                ArabicText.Contains(row.Monograph.ChemicalConstituents, term) ||
                row.MatchedDiseases.Count > 0)
            .ToList();

        return results
            .Take(take)
            .Select(row => new HerbSummaryDto(
                row.Monograph.Id,
                row.Monograph.NameAr ?? row.Monograph.NameEn ?? row.Monograph.ScientificName,
                row.Monograph.NameEn,
                row.Monograph.ScientificName,
                row.Monograph.ChemicalConstituents,
                // A disease-driven search shows only the diseases that matched; a name search shows all.
                (row.MatchedDiseases.Count > 0 ? row.MatchedDiseases : row.Monograph.Diseases.Select(link => link.Disease).ToList())
                    .Select(disease => new HerbUseDto(
                        disease.NameAr ?? disease.NameEn,
                        row.Monograph.Diseases.FirstOrDefault(link => link.DiseaseId == disease.Id)?.Dose,
                        row.Monograph.Diseases.FirstOrDefault(link => link.DiseaseId == disease.Id)?.MethodOfUse))
                    .DistinctBy(use => use.Disease)
                    .ToList(),
                inStock.Any(name => ArabicText.Contains(name, row.Monograph.NameAr))))
            .ToList();
    }

    public async Task<HerbDto?> GetAsync(int monographId, CancellationToken cancellationToken)
    {
        var monograph = await _db.Monographs
            .AsNoTracking()
            .Include(entity => entity.Diseases)
                .ThenInclude(link => link.Disease)
            .FirstOrDefaultAsync(entity => entity.Id == monographId, cancellationToken);

        if (monograph is null)
        {
            return null;
        }

        var stocked = await GetStockedHerbNamesAsync(cancellationToken);

        return new HerbDto(
            monograph.Id,
            monograph.NameAr ?? monograph.NameEn ?? monograph.ScientificName,
            monograph.NameEn,
            monograph.ScientificName,
            monograph.ChemicalConstituents,
            monograph.Contraindications,
            monograph.Warnings,
            monograph.Interactions,
            monograph.FertilityPregnancyLactation,
            monograph.DrivingMachines,
            monograph.UndesirableEffects,
            monograph.Overdose,
            monograph.Diseases
                .Select(link => new HerbUseDto(
                    link.Disease.NameAr ?? link.Disease.NameEn,
                    link.Dose,
                    link.MethodOfUse))
                .ToList(),
            stocked
                .Where(name => ArabicText.Contains(name, monograph.NameAr))
                .Distinct()
                .ToList());
    }

    /// <summary>Names of the herbal items the pharmacy actually has on the shelf.</summary>
    private async Task<List<string>> GetStockedHerbNamesAsync(CancellationToken cancellationToken) =>
        await _db.Items
            .AsNoTracking()
            .Where(item => item.Category == ItemCategory.Herbs)
            .Select(item => item.NameAr)
            .ToListAsync(cancellationToken);
}
