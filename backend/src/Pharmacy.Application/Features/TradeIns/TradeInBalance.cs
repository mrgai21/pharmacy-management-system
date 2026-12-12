namespace Pharmacy.Application.Features.TradeIns;

/// <summary>
/// The balance of an exchange: what the patient brought minus what they took. Positive means the pharmacy
/// owes them, negative means they owe the pharmacy. One place, so the screen and the record never disagree.
/// </summary>
public static class TradeInBalance
{
    public static decimal Net(decimal incomingTotal, decimal outgoingTotal) =>
        decimal.Round(incomingTotal - outgoingTotal, 2);

    /// <summary>True when the pharmacy pays the patient the difference.</summary>
    public static bool IsDueToCustomer(decimal net) => net > 0;

    public static string Describe(decimal net) => net switch
    {
        > 0 => "مستحق للعميل",
        < 0 => "مستحق على العميل",
        _ => "متعادل"
    };
}
