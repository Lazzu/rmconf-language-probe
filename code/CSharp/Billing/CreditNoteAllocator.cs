namespace MaxwellFixture.Billing;

/// <summary>
/// Spreads a credit note over the open invoices of one customer.
/// </summary>
public sealed class CreditNoteAllocator
{
    /// <summary>
    /// Allocate <paramref name="creditCents"/> against invoices in the order
    /// given, oldest first, until the credit is used up.
    /// </summary>
    /// <returns>
    /// The amount actually allocated. A credit larger than the open balance
    /// leaves a remainder unallocated; allocation never spreads a partial
    /// credit across two invoices.
    /// </returns>
    public long Allocate(long creditCents, IReadOnlyList<long> openInvoiceCents)
    {
        var remaining = creditCents;
        foreach (var open in openInvoiceCents)
        {
            if (remaining <= 0)
            {
                break;
            }

            var applied = System.Math.Min(remaining, open);
            remaining -= applied;
        }

        return creditCents - remaining;
    }
}

/// <summary>
/// A fee schedule read while allocating a credit note.
/// </summary>
public sealed class FeeSchedule
{
    /// <summary>The fee charged per allocated cent, in basis points.</summary>
    public int BasisPoints { get; init; }
}

/// <summary>
/// Allocates credit notes against open invoices, charging a schedule.
/// </summary>
public sealed class FeeChargingAllocator
{
    // An `injects` edge: the constructor takes a non-primitive type.
    private readonly FeeSchedule _schedule;

    // A `references` edge: a field whose type is not already injected.
    private readonly CreditNoteAllocator _allocator;

    /// <summary>Charges a fee schedule while allocating.</summary>
    public FeeChargingAllocator(FeeSchedule schedule)
    {
        _schedule = schedule;
        _allocator = new CreditNoteAllocator();
    }

    /// <summary>Allocate and report the fee the schedule adds.</summary>
    public long AllocateWithFee(long creditCents, IReadOnlyList<long> openInvoiceCents)
    {
        var allocated = _allocator.Allocate(creditCents, openInvoiceCents);
        return allocated + (allocated * _schedule.BasisPoints / 10_000);
    }
}

/// <summary>
/// Applies credit notes, charging a schedule. Exists so the allocator has a
/// caller and therefore a `calls` edge into it.
/// </summary>
public static class CreditNoteWorkflow
{
    /// <summary>Allocate a credit through a fee-charging allocator.</summary>
    public static long Allocate(long creditCents, IReadOnlyList<long> openInvoiceCents, FeeSchedule schedule)
    {
        var allocator = new FeeChargingAllocator(schedule);
        return allocator.AllocateWithFee(creditCents, openInvoiceCents);
    }
}
