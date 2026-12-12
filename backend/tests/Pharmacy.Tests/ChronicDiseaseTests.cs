using Pharmacy.Domain.Enums;

namespace Pharmacy.Tests;

/// <summary>
/// The chronic disease list comes from the clinic's follow-up sheet, and the pharmacist ticks it for
/// the patient. The names are stored in the database as text, so a rename here is a data change: these
/// tests pin the list and its Arabic labels.
/// </summary>
public sealed class ChronicDiseaseTests
{
    [Fact]
    public void The_list_matches_the_follow_up_sheet()
    {
        var codes = Enum.GetValues<ChronicDisease>().Select(value => value.ToString()).ToList();

        Assert.Equal(
            ["Dm", "Htn", "Ihd", "Chf", "Af", "Ckd", "Cld", "CopdAsthma", "PostCovid", "HypoHyperThyroidism", "OldCvs"],
            codes);
    }

    [Fact]
    public void Every_disease_has_an_Arabic_label()
    {
        foreach (var disease in Enum.GetValues<ChronicDisease>())
        {
            var label = disease.ToArabic();

            Assert.False(string.IsNullOrWhiteSpace(label));
            Assert.NotEqual(disease.ToString(), label);
        }
    }

    [Fact]
    public void The_dropdown_options_round_trip_to_the_enum()
    {
        var options = ChronicDiseaseExtensions.Options();

        Assert.Equal(Enum.GetValues<ChronicDisease>().Length, options.Count);
        Assert.All(options, option => Assert.True(Enum.TryParse<ChronicDisease>(option.Code, out _)));
    }
}
