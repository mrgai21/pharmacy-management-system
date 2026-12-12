namespace Pharmacy.Domain.Entities;

public enum PrescriptionRequiredReason
{
    /// <summary>The item is prescription-only and no prescription was attached to the line.</summary>
    Missing = 0,

    /// <summary>A prescription was attached but it belongs to a different item.</summary>
    MismatchedItem = 1
}

/// <summary>
/// Raised when a prescription-only medicine is about to be dispensed without a valid prescription.
/// The application layer turns this into a validation problem, so the sale is refused with a
/// message the pharmacist can act on.
/// </summary>
public sealed class PrescriptionRequiredException : InvalidOperationException
{
    public PrescriptionRequiredException(int itemId, PrescriptionRequiredReason reason)
        : base(reason == PrescriptionRequiredReason.Missing
            ? "هذا الصنف يُصرف بروشتة فقط، ولا توجد روشتة مرتبطة بالسطر."
            : "الروشتة المرتبطة بالسطر تخص صنفاً آخر.")
    {
        ItemId = itemId;
        Reason = reason;
    }

    public int ItemId { get; }

    public PrescriptionRequiredReason Reason { get; }
}
