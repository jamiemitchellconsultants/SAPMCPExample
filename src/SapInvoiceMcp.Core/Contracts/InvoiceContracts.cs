using System.Text.Json.Serialization;

namespace SapInvoiceMcp.Core.Contracts;

[JsonUnmappedMemberHandling(JsonUnmappedMemberHandling.Disallow)]
public sealed record CurrencyAmount
{
    [JsonConstructor]
    public CurrencyAmount(decimal amount, string currency)
    {
        Amount = amount;
        Currency = ContractGuards.Currency(currency);
    }

    public decimal Amount { get; }

    public string Currency { get; }
}

[JsonUnmappedMemberHandling(JsonUnmappedMemberHandling.Disallow)]
public sealed record SupplierInvoiceIdentity
{
    [JsonConstructor]
    public SupplierInvoiceIdentity(string supplierInvoice, string fiscalYear)
    {
        SupplierInvoice = ContractGuards.Required(supplierInvoice, nameof(supplierInvoice));
        FiscalYear = ContractGuards.FiscalYear(fiscalYear);
    }

    public string SupplierInvoice { get; }

    public string FiscalYear { get; }
}

[JsonUnmappedMemberHandling(JsonUnmappedMemberHandling.Disallow)]
public sealed record AccountingDocumentIdentity
{
    [JsonConstructor]
    public AccountingDocumentIdentity(
        string companyCode,
        string fiscalYear,
        string accountingDocument,
        string accountingDocumentItem)
    {
        CompanyCode = ContractGuards.Required(companyCode, nameof(companyCode));
        FiscalYear = ContractGuards.FiscalYear(fiscalYear);
        AccountingDocument = ContractGuards.Required(accountingDocument, nameof(accountingDocument));
        AccountingDocumentItem =
            ContractGuards.Required(accountingDocumentItem, nameof(accountingDocumentItem));
    }

    public string CompanyCode { get; }

    public string FiscalYear { get; }

    public string AccountingDocument { get; }

    public string AccountingDocumentItem { get; }
}

[JsonUnmappedMemberHandling(JsonUnmappedMemberHandling.Disallow)]
public sealed record SupplierInvoiceHeader
{
    [JsonConstructor]
    public SupplierInvoiceHeader(
        string companyCode,
        string supplier,
        string documentDate,
        string postingDate,
        string supplierInvoiceId,
        CurrencyAmount grossAmount)
    {
        CompanyCode = ContractGuards.Required(companyCode, nameof(companyCode));
        Supplier = ContractGuards.Required(supplier, nameof(supplier));
        DocumentDate = ContractGuards.Required(documentDate, nameof(documentDate));
        PostingDate = ContractGuards.Required(postingDate, nameof(postingDate));
        SupplierInvoiceId = ContractGuards.Required(supplierInvoiceId, nameof(supplierInvoiceId));
        GrossAmount = grossAmount ?? throw new ArgumentNullException(nameof(grossAmount));
    }

    public string CompanyCode { get; }

    public string Supplier { get; }

    public string DocumentDate { get; }

    public string PostingDate { get; }

    public string SupplierInvoiceId { get; }

    public CurrencyAmount GrossAmount { get; }
}

[JsonUnmappedMemberHandling(JsonUnmappedMemberHandling.Disallow)]
public sealed record PurchaseOrderReferenceLine
{
    [JsonConstructor]
    public PurchaseOrderReferenceLine(
        string purchaseOrder,
        string purchaseOrderItem,
        CurrencyAmount amount)
    {
        PurchaseOrder = ContractGuards.Required(purchaseOrder, nameof(purchaseOrder));
        PurchaseOrderItem = ContractGuards.Required(purchaseOrderItem, nameof(purchaseOrderItem));
        Amount = amount ?? throw new ArgumentNullException(nameof(amount));
    }

    public string PurchaseOrder { get; }

    public string PurchaseOrderItem { get; }

    public CurrencyAmount Amount { get; }
}

[JsonUnmappedMemberHandling(JsonUnmappedMemberHandling.Disallow)]
public sealed record PurchaseOrderSupplierInvoiceDraft
{
    [JsonConstructor]
    public PurchaseOrderSupplierInvoiceDraft(
        SupplierInvoiceHeader header,
        IEnumerable<PurchaseOrderReferenceLine> lines)
    {
        Header = header ?? throw new ArgumentNullException(nameof(header));
        Lines = ContractGuards.NonEmpty(lines, nameof(lines));
    }

    public SupplierInvoiceHeader Header { get; }

    public IReadOnlyList<PurchaseOrderReferenceLine> Lines { get; }
}

[JsonUnmappedMemberHandling(JsonUnmappedMemberHandling.Disallow)]
public sealed record SupplierInvoicePostingPlan
{
    [JsonConstructor]
    public SupplierInvoicePostingPlan(
        string planId,
        string callerId,
        string tenantId,
        DateTimeOffset expiresAt,
        string payloadFingerprint,
        PurchaseOrderSupplierInvoiceDraft draft)
    {
        PlanId = ContractGuards.Required(planId, nameof(planId));
        CallerId = ContractGuards.Required(callerId, nameof(callerId));
        TenantId = ContractGuards.Required(tenantId, nameof(tenantId));
        ExpiresAt = expiresAt;
        PayloadFingerprint = ContractGuards.Required(payloadFingerprint, nameof(payloadFingerprint));
        Draft = draft ?? throw new ArgumentNullException(nameof(draft));
    }

    public string PlanId { get; }

    public string CallerId { get; }

    public string TenantId { get; }

    public DateTimeOffset ExpiresAt { get; }

    public string PayloadFingerprint { get; }

    public PurchaseOrderSupplierInvoiceDraft Draft { get; }
}

[JsonUnmappedMemberHandling(JsonUnmappedMemberHandling.Disallow)]
public sealed record SupplierInvoiceConfirmation
{
    [JsonConstructor]
    public SupplierInvoiceConfirmation(string planId, string payloadFingerprint, bool confirmed)
    {
        PlanId = ContractGuards.Required(planId, nameof(planId));
        PayloadFingerprint = ContractGuards.Required(payloadFingerprint, nameof(payloadFingerprint));
        Confirmed = confirmed;
    }

    public string PlanId { get; }

    public string PayloadFingerprint { get; }

    public bool Confirmed { get; }
}

[JsonUnmappedMemberHandling(JsonUnmappedMemberHandling.Disallow)]
public sealed record PostedSupplierInvoice
{
    [JsonConstructor]
    public PostedSupplierInvoice(SupplierInvoiceIdentity identity)
    {
        Identity = identity ?? throw new ArgumentNullException(nameof(identity));
    }

    public SupplierInvoiceIdentity Identity { get; }
}
