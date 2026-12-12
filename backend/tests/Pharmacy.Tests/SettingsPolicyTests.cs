using Pharmacy.Application.Features.Settings;

namespace Pharmacy.Tests;

/// <summary>
/// Two of these settings are promises to the patient: how long a sale can come back, and how early the
/// system warns about expiry. The bounds are pinned here so a bad save is refused before it reaches the
/// database.
/// </summary>
public sealed class SettingsPolicyTests
{
    [Theory]
    [InlineData(null, 90)]
    [InlineData("0", 90)]
    [InlineData("366", 90)]
    [InlineData("60", 60)]
    public void Expiry_window_uses_the_same_bounds_for_reads_and_writes(string? value, int expected) =>
        Assert.Equal(expected, SettingsPolicy.ExpiryDays(value));

    [Fact]
    public void A_stored_number_is_read_as_a_whole_number_of_days()
    {
        Assert.Equal(30, SettingsPolicy.Days("30", 0));
        Assert.Equal(90, SettingsPolicy.Days("90", 0));
    }

    [Fact]
    public void A_value_that_is_not_a_number_falls_back()
    {
        Assert.Equal(7, SettingsPolicy.Days(null, 7));
        Assert.Equal(7, SettingsPolicy.Days("", 7));
        Assert.Equal(7, SettingsPolicy.Days("thirty", 7));
    }

    [Fact]
    public void A_value_outside_the_allowed_range_falls_back()
    {
        Assert.Equal(7, SettingsPolicy.Days("-1", 7));
        Assert.Equal(7, SettingsPolicy.Days("400", 7));
        Assert.Equal(SettingsPolicy.MaxWindowDays, SettingsPolicy.Days("365", 7));
    }

    [Fact]
    public void A_pharmacy_with_no_name_cannot_be_saved()
    {
        var errors = SettingsPolicy.Validate("  ", null, null, null, 0, 90);

        Assert.True(errors.ContainsKey("pharmacyName"));
    }

    [Fact]
    public void A_name_longer_than_the_column_is_refused()
    {
        var errors = SettingsPolicy.Validate(new string('ن', 121), null, null, null, 0, 90);

        Assert.True(errors.ContainsKey("pharmacyName"));
    }

    [Fact]
    public void A_return_window_of_zero_means_no_limit_and_is_allowed()
    {
        var errors = SettingsPolicy.Validate("صيدلية النور", null, null, null, 0, 90);

        Assert.Empty(errors);
    }

    [Fact]
    public void A_return_window_outside_a_year_is_refused()
    {
        Assert.True(SettingsPolicy.Validate("صيدلية النور", null, null, null, -1, 90).ContainsKey("returnWindowDays"));
        Assert.True(SettingsPolicy.Validate("صيدلية النور", null, null, null, 366, 90).ContainsKey("returnWindowDays"));
    }

    [Fact]
    public void The_expiry_alert_has_to_look_at_least_one_day_ahead()
    {
        Assert.True(SettingsPolicy.Validate("صيدلية النور", null, null, null, 0, 0).ContainsKey("expiryAlertDays"));
        Assert.True(SettingsPolicy.Validate("صيدلية النور", null, null, null, 0, 366).ContainsKey("expiryAlertDays"));
        Assert.Empty(SettingsPolicy.Validate("صيدلية النور", null, null, null, 0, 1));
    }
}
