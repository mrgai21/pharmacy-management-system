using Pharmacy.Application.Features.Herbs;

namespace Pharmacy.Tests;

/// <summary>
/// The herbal search has to match what a pharmacist actually types: the same word with or without the
/// hamza, with a ta marbuta or a ha, and with or without diacritics.
/// </summary>
public sealed class ArabicTextTests
{
    [Theory]
    [InlineData("أعشاب", "اعشاب")]
    [InlineData("إسهال", "اسهال")]
    [InlineData("آلام", "الام")]
    [InlineData("مستشفى", "مستشفي")]
    [InlineData("حُمّى", "حمي")]
    [InlineData("زعتر", "زعتر")]
    public void Normalize_folds_the_letter_variants(string typed, string expected) =>
        Assert.Equal(expected, ArabicText.Normalize(typed));

    [Fact]
    public void Normalize_strips_diacritics_and_tatweel() =>
        Assert.Equal("عرقسوس", ArabicText.Normalize("عَـرْقَسُوس"));

    [Fact]
    public void Normalize_folds_ta_marbuta_to_ha() =>
        Assert.Equal("حراره", ArabicText.Normalize("حرارة"));

    [Fact]
    public void Normalize_lowercases_latin() =>
        Assert.Equal("chamomile", ArabicText.Normalize("Chamomile"));

    [Theory]
    [InlineData("السعال", "سعال")]
    [InlineData("أعشاب طبية", "اعشاب")]
    [InlineData("Peppermint oil", "pepper")]
    public void Contains_matches_across_the_variants(string haystack, string needle) =>
        Assert.True(ArabicText.Contains(haystack, needle));

    [Fact]
    public void Contains_treats_an_empty_needle_as_a_match() =>
        Assert.True(ArabicText.Contains("زعتر", "  "));

    [Fact]
    public void Contains_does_not_match_a_different_word() =>
        Assert.False(ArabicText.Contains("زعتر", "يانسون"));
}
