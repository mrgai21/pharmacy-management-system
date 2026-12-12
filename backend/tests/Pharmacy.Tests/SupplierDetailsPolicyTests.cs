using Pharmacy.Application.DTOs.Purchases;
using Pharmacy.Application.Features.Suppliers.Commands.SaveSupplier;

namespace Pharmacy.Tests;

public sealed class SupplierDetailsPolicyTests
{
    [Fact]
    public void Supplier_requires_code_and_name_but_not_contact_information()
    {
        Assert.Empty(SupplierDetailsPolicy.Validate(new("SUP-01", "شركة", null, null, null, null)));
        var errors = SupplierDetailsPolicy.Validate(new(" ", null, null, null, null, null));
        Assert.Contains("code", errors.Keys);
        Assert.Contains("name", errors.Keys);
    }

    [Fact]
    public void Contacts_must_fit_storage_without_truncation()
    {
        var errors = SupplierDetailsPolicy.Validate(new("SUP-01", "شركة", new string('1', 31), null, new string('a', 301), null));
        Assert.Contains("phone", errors.Keys);
        Assert.Contains("address", errors.Keys);
    }
}
