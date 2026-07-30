using System.Text.Json.Serialization;

namespace SapInvoiceMcp.Core.Contracts;

[JsonUnmappedMemberHandling(JsonUnmappedMemberHandling.Disallow)]
public sealed record NormalizedSapError
{
    [JsonConstructor]
    public NormalizedSapError(string code, string message, string category, bool retryable)
    {
        Code = ContractGuards.Required(code, nameof(code));
        Message = ContractGuards.Required(message, nameof(message));
        Category = ContractGuards.Required(category, nameof(category));
        Retryable = retryable;
    }

    public string Code { get; }

    public string Message { get; }

    public string Category { get; }

    public bool Retryable { get; }
}

[JsonUnmappedMemberHandling(JsonUnmappedMemberHandling.Disallow)]
public sealed record CallerIdentity
{
    [JsonConstructor]
    public CallerIdentity(string subject, string authenticationScheme)
    {
        Subject = ContractGuards.Required(subject, nameof(subject));
        AuthenticationScheme =
            ContractGuards.Required(authenticationScheme, nameof(authenticationScheme));
    }

    public string Subject { get; }

    public string AuthenticationScheme { get; }
}

[JsonUnmappedMemberHandling(JsonUnmappedMemberHandling.Disallow)]
public sealed record TenantIdentity
{
    [JsonConstructor]
    public TenantIdentity(string tenantId)
    {
        TenantId = ContractGuards.Required(tenantId, nameof(tenantId));
    }

    public string TenantId { get; }
}

public enum AuthorizationOutcome
{
    Denied,
    Allowed,
}

[JsonUnmappedMemberHandling(JsonUnmappedMemberHandling.Disallow)]
public sealed record AuthorizationDecision
{
    [JsonConstructor]
    public AuthorizationDecision(AuthorizationOutcome outcome, string reasonCode)
    {
        Outcome = outcome;
        ReasonCode = ContractGuards.Required(reasonCode, nameof(reasonCode));
    }

    public AuthorizationOutcome Outcome { get; }

    public string ReasonCode { get; }
}

public enum AuditOutcomeKind
{
    Rejected,
    Succeeded,
    Failed,
}

[JsonUnmappedMemberHandling(JsonUnmappedMemberHandling.Disallow)]
public sealed record AuditOutcome
{
    [JsonConstructor]
    public AuditOutcome(string operation, AuditOutcomeKind outcome, string reasonCode)
    {
        Operation = ContractGuards.Required(operation, nameof(operation));
        Outcome = outcome;
        ReasonCode = ContractGuards.Required(reasonCode, nameof(reasonCode));
    }

    public string Operation { get; }

    public AuditOutcomeKind Outcome { get; }

    public string ReasonCode { get; }
}
