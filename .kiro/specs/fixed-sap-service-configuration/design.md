# Design Document

## Overview

Stage 3 introduces a closed configuration boundary, fixed SAP service topology, reviewed metadata
validation, an explicit metadata refresh workflow, and a test-only fake SAP server.

The design is intentionally narrower than a reusable OData client. It establishes transport and
schema evidence needed by later stages without implementing invoice posting, payment queries, or
MCP exposure.

## Goals

- Configure one deployment origin and exactly two compiled service roots.
- Reject unsafe, secret-bearing, unknown, or over-broad configuration.
- Resolve authentication through narrow secret-provider contracts.
- Validate exact target-release SAP members from reviewed snapshots.
- Keep normal runtime startup offline with respect to metadata.
- Refresh both snapshots explicitly, reviewably, and atomically.
- Provide executable route and transport evidence through a loopback fake server.

## Non-Goals

- General SAP service discovery or registry behavior.
- Generic OData request construction.
- Supplier-invoice posting semantics.
- Recently-paid invoice query semantics.
- MCP tools, resources, or transport.
- Vendor-specific secret vault integration.
- Live SAP tests in normal CI.
- Substitution of guessed SAP fields when target-release metadata is incomplete.

## Architecture

```mermaid
flowchart LR
    C["Closed JSON configuration"] --> V["Configuration validator"]
    P["Credential provider registry"] --> V
    V --> R["Resolved SAP deployment"]
    S1["Supplier invoice snapshot"] --> M["Metadata validator"]
    S2["Operational accounting snapshot"] --> M
    R --> M
    M --> O["Offline runtime-ready state"]

    A["Explicit metadata refresh command"] --> H["Bounded SAP HTTP policy"]
    R --> H
    P --> H
    H --> F1["Fixed supplier $metadata"]
    H --> F2["Fixed accounting $metadata"]
    F1 --> X["Candidate validation and review diff"]
    F2 --> X
    X --> W["Atomic pair replacement and manifest update"]
```

### Project placement

| Project | Responsibility |
| --- | --- |
| `SapInvoiceMcp.Core` | Existing business contracts only; no Stage 3 transport configuration |
| `SapInvoiceMcp.Sap` | Configuration, fixed roots, provider contracts, HTTP policy, metadata model and validation |
| `SapInvoiceMcpServer` | Composition root and explicit metadata refresh command |
| `SapInvoiceMcp.Tests` | Configuration tests, hostile metadata tests, fake providers, and loopback fake SAP server |

## Components and Interfaces

### Fixed service catalog

Use a sealed catalog with two named service descriptors. It must not expose mutation or accept
configuration-supplied descriptors.

```csharp
internal static class SapFixedServices
{
    internal const string SupplierInvoiceRoot =
        "/sap/opu/odata/sap/API_SUPPLIERINVOICE_PROCESS_SRV";

    internal const string OperationalAccountingRoot =
        "/sap/opu/odata/sap/API_OPLACCTGDOCITEMCUBE_SRV";
}
```

URI construction uses `Uri` parsing plus explicit component validation. String concatenation is
allowed only after the origin is normalized to a scheme/authority root and the service path is
selected from the fixed catalog.

### Configuration model

The external document is closed and secret-free:

```text
Sap
├── Origin
├── Client?                  exactly three digits
├── Profile                  Production | Test | approved sandbox
├── Authentication
│   ├── Scheme               OAuthClientCredentials | ClientCertificate | Fake | Basic?
│   └── ProviderReference    opaque identifier
├── AllowedCompanyCodes[]
├── Limits
│   ├── RequestTimeout
│   ├── MaxConcurrency
│   ├── MaxResponseBytes
│   ├── MaxPageSize
│   └── MaxPages
└── Metadata
    ├── SupplierInvoiceSnapshot
    └── OperationalAccountingSnapshot
```

Deserialization must reject unmapped members. Validation produces an immutable resolved deployment
object; downstream code must not consume raw configuration.

Limit maxima must be policy constants in code, not values that configuration can raise. Exact
numerical defaults and ceilings are implementation decisions to be documented and tested when the
stage is applied.

Snapshot paths may identify only local regular files beneath an approved metadata directory.
Canonical path checks prevent traversal and aliases outside that directory.

### Authentication providers

Provider contracts are separated by credential kind:

```csharp
internal interface IOAuthClientCredentialsProvider
{
    ValueTask<AccessTokenLease> AcquireAsync(CancellationToken cancellationToken);
}

internal interface IClientCertificateProvider
{
    ValueTask<ClientCertificateLease> AcquireAsync(CancellationToken cancellationToken);
}
```

Leases own disposal and expose no serializable secret representation. Provider registration maps an
opaque reference and expected scheme to an in-process provider. A scheme mismatch or unknown
reference fails validation.

Fake providers live in the test assembly. Basic authentication is absent unless an evidenced
on-premise sandbox requirement exists; if added, its interface and registration are explicitly
non-production.

### Resolved SAP deployment

The resolved object contains:

- normalized HTTPS origin, or an explicitly validated loopback HTTP test origin;
- optional validated SAP client;
- normalized allowed-company-code set using ordinal comparison;
- immutable bounded limits;
- the selected provider handle;
- exactly two resolved service URIs; and
- validated local snapshot descriptors.

It contains no raw password, token, private key, caller-controlled request data, or extensible
service map.

### Bounded HTTP policy

One SAP HTTP boundary owns:

- concurrency admission through a bounded semaphore;
- linked cancellation with per-request timeout;
- response-header-first completion;
- streaming reads capped at `MaxResponseBytes`;
- safe redirect behavior;
- optional server-controlled SAP client placement;
- credential application immediately before send; and
- deterministic cleanup.

Automatic redirect following should be disabled. If redirect support is necessary for an approved
SAP deployment, each hop must be handled explicitly and accepted only when scheme, host, and
effective port match the configured origin. Authorization is never copied before validation.

Stage 3 adds only the request shapes needed for metadata refresh and fake-server boundary tests.
Later stages may reuse the policy but cannot expose it as arbitrary OData input.

## Metadata Model and Validation

### Snapshot layout

```text
src/SapInvoiceMcp.Sap/Metadata/
├── API_SUPPLIERINVOICE_PROCESS_SRV.xml
├── API_OPLACCTGDOCITEMCUBE_SRV.xml
└── manifest.json
```

The manifest contains deterministic service identifiers, relative filenames, and a cryptographic
content digest. It excludes retrieval timestamps, hostnames, absolute paths, tenant URLs, and live
business data.

### Secure parsing

Use framework XML APIs configured with:

- `DtdProcessing.Prohibit`;
- `XmlResolver = null`;
- a bounded input stream;
- explicit depth, element-count, attribute-count, and text-size policy where framework APIs do not
  provide equivalent limits; and
- no schema or resource retrieval from the network.

Validation must operate on namespace-qualified CSDL constructs and reject ambiguous matches rather
than using loose local-name searches.

### Evidence contract

The exact navigation, key, entity, and property names beyond the prompt-fixed
`A_SupplierInvoice` must come from authorized, reviewed target-release snapshots.

Implementation proceeds in this order:

1. Acquire both candidate snapshots through the explicit refresh path.
2. Sanitize and review them.
3. Record the exact required members in a typed evidence contract.
4. Validate that each member exists on the correct entity/type with a compatible role and type.
5. Add negative fixtures that remove, rename, duplicate, or type-change each required member.

If the evidence cannot prove every required field, configuration fails and Stage 3 stops.

## Metadata Refresh Workflow

```mermaid
sequenceDiagram
    actor Admin
    participant Command as Refresh command
    participant SAP as Fixed SAP origin
    participant Validator as Metadata validator
    participant Store as Snapshot store

    Admin->>Command: refresh-metadata with explicit review mode
    Command->>SAP: GET supplier fixed-root/$metadata
    SAP-->>Command: bounded XML stream
    Command->>SAP: GET accounting fixed-root/$metadata
    SAP-->>Command: bounded XML stream
    Command->>Validator: validate both candidates
    Validator-->>Command: exact evidence or failure
    Command->>Admin: deterministic secret-safe diff
    alt explicitly accepted
        Command->>Store: replace pair and manifest atomically
        Store-->>Command: committed pair
    else rejected or failed
        Command->>Store: retain prior pair
    end
```

The command downloads into a temporary staging directory on the same filesystem as the destination.
It validates and computes the manifest before mutation. Replacement uses a transaction-like
protocol:

1. Stage the complete new generation.
2. Preserve the prior generation.
3. Switch one generation pointer or directory rename atomically where supported.
4. Verify the committed manifest and digests.
5. Restore the prior generation on failure.

The implementation must test the chosen protocol on every supported platform. If reliable atomic
pair semantics cannot be achieved, implementation stops instead of risking a mixed pair.

The review diff is deterministic: normalized line endings, stable file order, no timestamps, no
absolute paths, and bounded output. Acceptance is an explicit command option or interaction; merely
running refresh cannot replace files.

## Runtime Startup

Normal startup uses a distinct composition path from the refresh command:

1. Deserialize and validate closed configuration.
2. Resolve the two fixed service URIs and provider reference.
3. Read the local manifest and snapshots.
4. Verify digests and exact metadata evidence.
5. Publish an immutable runtime-ready SAP deployment object.

No `HttpClient.SendAsync` call is reachable from these startup steps. A test injects a handler that
throws on any request and proves startup remains successful with valid local snapshots.

## Fake SAP Server

The fake server is test infrastructure, not production code. It binds a listener explicitly to
`127.0.0.1` or `::1` on an ephemeral port and advertises that exact origin to tests.

Its route table contains only:

| Method | Route |
| --- | --- |
| `GET` | Supplier Invoice Service `/$metadata` |
| `GET` | Operational Accounting Service `/$metadata` |
| `GET` or `HEAD` | Exact reviewed CSRF acquisition request shape |
| `POST` | Supplier Invoice Service `/A_SupplierInvoice` |
| `GET` | Operational Accounting Service exact reviewed item entity |

The exact CSRF method and operational entity name are filled from reviewed evidence before
implementation. Requests not matching the strict method, escaped path, casing, and bounded query
policy return a deterministic rejection.

The journal stores only allow-listed headers and a size-capped body. Authorization, cookies,
client-certificate details, access tokens, and CSRF token values are redacted or omitted.

## Error Handling

Configuration and metadata failures use typed error categories:

- configuration shape or unknown property;
- unsafe origin;
- invalid profile/authentication combination;
- unknown or mismatched provider reference;
- unapproved company code;
- policy limit violation;
- metadata parse/security violation;
- service identity or digest mismatch;
- required metadata evidence missing or incompatible;
- bounded HTTP failure;
- cross-origin redirect;
- review declined; and
- atomic replacement failure.

Messages identify the failing property or evidence role but never echo credential values, complete
URLs containing unsafe content, metadata bodies, or sensitive headers.

## Testing Strategy

### Unit tests

- Closed JSON shape and unknown-member rejection.
- SAP client, company-code, profile/authentication, origin, path, and limit boundaries.
- Exact fixed-root resolution.
- Provider registration and scheme matching.
- Secure XML parsing and exact CSDL evidence checks.
- Manifest stability and digest verification.

### Component tests

- Bounded HTTP behavior against the fake SAP server.
- Same-origin and cross-origin redirect handling.
- Metadata refresh success, decline, download failure, validation failure, and replacement failure.
- Startup with a network handler that fails if invoked.
- Strict route rejection and secret-free request journaling.

### Repository checks

- Locked restore, warning-free build, tests, and format verification.
- Narrative validation.
- Searches for credential-shaped configuration, live tenant material, third-service registries,
  arbitrary OData request surfaces, and premature MCP or business behavior.

## Requirement Traceability

| Requirement | Design areas |
| --- | --- |
| 1 | Fixed service catalog, resolved deployment |
| 2 | Configuration model, error handling |
| 3 | URI validation, bounded HTTP policy |
| 4 | Authentication providers |
| 5 | Bounded HTTP policy |
| 6 | Metadata model and validation |
| 7 | Runtime startup |
| 8 | Metadata refresh workflow |
| 9 | Fake SAP server |
| 10 | Non-goals, testing strategy, delivery gates |

## Security Considerations

- Treat configuration as untrusted even though it is deployment-controlled.
- Resolve and validate paths before reading or replacing files.
- Never infer authority from MCP inputs, tool descriptions, or metadata.
- Never log credentials, invoice payloads, supplier/payment data, cookies, or CSRF tokens.
- Keep fake providers and loopback HTTP unreachable in production profiles.
- Do not permit metadata to trigger code generation, dynamic tools, network resolution, or service
  discovery.

## Open Evidence Gates

These are blockers, not implementation discretion:

1. Exact target SAP release and authorized source of both metadata documents.
2. Exact supplier-invoice PO-reference navigation and response keys.
3. Exact operational accounting entity and required property names/types.
4. Whether an on-premise sandbox genuinely requires Basic authentication.
5. Concrete numeric defaults and maximum limits approved for the deployment.
6. Cross-platform atomic snapshot-pair replacement mechanism.
