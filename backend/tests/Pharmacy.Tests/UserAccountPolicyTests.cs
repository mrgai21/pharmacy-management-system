using Pharmacy.Application.Features.Users;

namespace Pharmacy.Tests;

/// <summary>
/// Staff accounts are the pharmacy's own administration: a login name that can be typed, a password
/// long enough to matter, a discount ceiling inside 0-100, rights that exist, and always one
/// administrator left standing.
/// </summary>
public sealed class UserAccountPolicyTests
{
    [Theory]
    [InlineData("ab")]
    [InlineData("")]
    [InlineData("  ")]
    [InlineData("with space")]
    [InlineData("semi;colon")]
    public void A_login_name_that_cannot_be_typed_is_refused(string userName) =>
        Assert.False(UserAccountPolicy.IsValidUserName(userName));

    [Theory]
    [InlineData("sara")]
    [InlineData("ahmed.samir")]
    [InlineData("mona_hassan")]
    [InlineData("user-01")]
    [InlineData("أحمد")]
    public void A_normal_login_name_is_accepted(string userName) =>
        Assert.True(UserAccountPolicy.IsValidUserName(userName));

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("1234567")]
    public void A_short_or_missing_password_is_refused(string? password) =>
        Assert.NotNull(UserAccountPolicy.PasswordProblem(password));

    [Fact]
    public void A_password_of_eight_characters_is_enough() =>
        Assert.Null(UserAccountPolicy.PasswordProblem("12345678"));

    [Theory]
    [InlineData(-1)]
    [InlineData(101)]
    public void A_discount_ceiling_outside_zero_to_hundred_is_refused(decimal percent) =>
        Assert.NotNull(UserAccountPolicy.DiscountProblem(percent));

    [Theory]
    [InlineData(0)]
    [InlineData(5)]
    [InlineData(100)]
    public void A_discount_ceiling_inside_the_range_is_accepted(decimal percent) =>
        Assert.Null(UserAccountPolicy.DiscountProblem(percent));

    [Fact]
    public void A_permission_the_catalog_does_not_know_is_reported()
    {
        var unknown = UserAccountPolicy.UnknownPermissions(
            ["items.read", "items.destroy", "items.read"],
            ["items.read", "sales.create"]);

        Assert.Equal(["items.destroy"], unknown);
    }

    [Fact]
    public void The_last_administrator_cannot_be_switched_off()
    {
        Assert.True(UserAccountPolicy.LeavesNoAdministrator(0, staysActiveAdministrator: false));
        Assert.False(UserAccountPolicy.LeavesNoAdministrator(1, staysActiveAdministrator: false));
        Assert.False(UserAccountPolicy.LeavesNoAdministrator(0, staysActiveAdministrator: true));
    }
}
