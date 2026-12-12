using Pharmacy.Application.Common.Errors;
using Pharmacy.Application.Features.Shifts;

namespace Pharmacy.Tests;

/// <summary>
/// Handing the drawer over (FR-6): the count becomes the next float, so a negative count, handing the
/// drawer to yourself, or handing it to someone already holding one are all refused.
/// </summary>
public sealed class ShiftHandoverPolicyTests
{
    [Fact]
    public void A_negative_count_is_refused()
    {
        var error = ShiftHandoverPolicy.ValidateCountedCash(-1m);

        Assert.NotNull(error);
        Assert.Equal(ErrorType.Validation, error!.Type);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(150.75)]
    public void A_zero_or_positive_count_is_accepted(decimal counted)
    {
        Assert.Null(ShiftHandoverPolicy.ValidateCountedCash(counted));
    }

    [Fact]
    public void The_drawer_cannot_be_handed_to_the_person_holding_it()
    {
        var error = ShiftHandoverPolicy.ValidateReceiver(receiverId: 7, currentHolderId: 7);

        Assert.NotNull(error);
        Assert.Equal(ErrorType.Validation, error!.Type);
    }

    [Fact]
    public void Another_employee_can_receive_it()
    {
        Assert.Null(ShiftHandoverPolicy.ValidateReceiver(receiverId: 8, currentHolderId: 7));
    }

    [Fact]
    public void A_receiver_with_an_open_shift_is_refused()
    {
        var error = ShiftHandoverPolicy.ValidateReceiverIsFree(true);

        Assert.NotNull(error);
        Assert.Equal(ErrorType.Conflict, error!.Type);
        Assert.Null(ShiftHandoverPolicy.ValidateReceiverIsFree(false));
    }
}
