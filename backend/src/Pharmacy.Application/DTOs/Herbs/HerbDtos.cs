namespace Pharmacy.Application.DTOs.Herbs;

/// <summary>One disease a herb is used for, with the dose and the way it is taken.</summary>
public sealed record HerbUseDto(string Disease, string? Dose, string? MethodOfUse);

/// <summary>A herb as the search list shows it.</summary>
public sealed record HerbSummaryDto(
    int Id,
    string NameAr,
    string? NameEn,
    string ScientificName,
    string? Constituents,
    IReadOnlyList<HerbUseDto> Uses,
    bool InStock);

/// <summary>The full monograph: what the pharmacist needs before answering a question.</summary>
public sealed record HerbDto(
    int Id,
    string NameAr,
    string? NameEn,
    string ScientificName,
    string? Constituents,
    string? Contraindications,
    string? Warnings,
    string? Interactions,
    string? FertilityPregnancyLactation,
    string? DrivingMachines,
    string? UndesirableEffects,
    string? Overdose,
    IReadOnlyList<HerbUseDto> Uses,
    IReadOnlyList<string> StockItems);
