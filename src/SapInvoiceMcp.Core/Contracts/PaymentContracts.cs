using System.Text.Json.Serialization;

namespace SapInvoiceMcp.Core.Contracts;

[JsonUnmappedMemberHandling(JsonUnmappedMemberHandling.Disallow)]
public sealed record RecentPaidInvoicesQuery
{
    public const int DefaultLookbackDays = 7;
    public const int MaximumLookbackDays = 31;

    [JsonConstructor]
    public RecentPaidInvoicesQuery(int lookbackDays = DefaultLookbackDays)
    {
        if (lookbackDays is < 1 or > MaximumLookbackDays)
        {
            throw new ArgumentOutOfRangeException(
                nameof(lookbackDays),
                $"Lookback must be between 1 and {MaximumLookbackDays} days.");
        }

        LookbackDays = lookbackDays;
    }

    public int LookbackDays { get; }
}

[JsonUnmappedMemberHandling(JsonUnmappedMemberHandling.Disallow)]
public sealed record ClearingEvidence
{
    [JsonConstructor]
    public ClearingEvidence(
        bool isCleared,
        string clearingDate,
        AccountingDocumentIdentity clearingDocument)
    {
        if (!isCleared)
        {
            throw new ArgumentException("Paid invoice evidence must be cleared.", nameof(isCleared));
        }

        IsCleared = isCleared;
        ClearingDate = ContractGuards.Required(clearingDate, nameof(clearingDate));
        ClearingDocument =
            clearingDocument ?? throw new ArgumentNullException(nameof(clearingDocument));
    }

    public bool IsCleared { get; }

    public string ClearingDate { get; }

    public AccountingDocumentIdentity ClearingDocument { get; }
}

[JsonUnmappedMemberHandling(JsonUnmappedMemberHandling.Disallow)]
public sealed record PaidSupplierInvoice
{
    [JsonConstructor]
    public PaidSupplierInvoice(
        SupplierInvoiceIdentity invoice,
        AccountingDocumentIdentity payableItem,
        string supplier,
        CurrencyAmount amount,
        ClearingEvidence clearingEvidence)
    {
        Invoice = invoice ?? throw new ArgumentNullException(nameof(invoice));
        PayableItem = payableItem ?? throw new ArgumentNullException(nameof(payableItem));
        Supplier = ContractGuards.Required(supplier, nameof(supplier));
        Amount = amount ?? throw new ArgumentNullException(nameof(amount));
        ClearingEvidence =
            clearingEvidence ?? throw new ArgumentNullException(nameof(clearingEvidence));
    }

    public SupplierInvoiceIdentity Invoice { get; }

    public AccountingDocumentIdentity PayableItem { get; }

    public string Supplier { get; }

    public CurrencyAmount Amount { get; }

    public ClearingEvidence ClearingEvidence { get; }
}
