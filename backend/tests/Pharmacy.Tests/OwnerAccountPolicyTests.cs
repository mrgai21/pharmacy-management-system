using Pharmacy.Application.Features.Reports;

namespace Pharmacy.Tests;

/// <summary>
/// The owner's login is created once during setup and belongs to him alone, so a short user name or a
/// weak password is refused before anything is sent to the online service.
/// </summary>
public sealed class OwnerAccountPolicyTests
{
    [Fact]
    public void A_user_name_and_a_long_enough_password_pass()
    {
        var errors = OwnerAccountPolicy.Validate("owner", "OwnerPass@2026");

        Assert.Empty(errors);
    }

    [Theory]
    [InlineData("", "OwnerPass@2026")]
    [InlineData("ab", "OwnerPass@2026")]
    [InlineData("owner", "short")]
    [InlineData("owner", "")]
    public void A_short_user_name_or_password_is_refused(string userName, string password)
    {
        Assert.NotEmpty(OwnerAccountPolicy.Validate(userName, password));
    }

    [Fact]
    public void The_password_needs_at_least_ten_characters()
    {
        Assert.Contains("password", OwnerAccountPolicy.Validate("owner", new string('a', OwnerAccountPolicy.MinimumPasswordLength - 1)));
        Assert.Empty(OwnerAccountPolicy.Validate("owner", new string('a', OwnerAccountPolicy.MinimumPasswordLength)));
    }
}
