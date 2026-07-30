# Requirements Document

## Introduction

This specification defines Stage 3 of the SAP Invoice MCP server: secret-free deployment
configuration and reviewed metadata for exactly two fixed SAP OData V2 services.

The stage does not implement invoice posting, recently-paid invoice queries, MCP tools, MCP
resources, or a general SAP/OData proxy. Runtime startup must remain metadata-network-free.

Source authority:

- `plans/03-fixed-sap-service-configuration-plan.md`
- `SAPProxyMCPServerBuilder/prompts/03-fixed-sap-service-configuration.md`
- `SAPProxyMCPServerBuilder/prompts/00-reusable-contract.md`

## Glossary

- **Deployment configuration**: Non-secret JSON configuration supplied outside MCP arguments.
- **Fixed service**: One of the two service roots compiled into the application.
- **Supplier Invoice Service**:
  `/sap/opu/odata/sap/API_SUPPLIERINVOICE_PROCESS_SRV`.
- **Operational Accounting Service**:
  `/sap/opu/odata/sap/API_OPLACCTGDOCITEMCUBE_SRV`.
- **Credential provider reference**: An opaque identifier used to resolve credentials outside the
  JSON configuration.
- **Reviewed snapshot**: A checked-in, sanitized `$metadata` document accepted by a human reviewer.
- **Metadata refresh command**: An explicit administrative command that fetches and validates the
  two fixed metadata documents.
- **Runtime**: Normal server startup and operation, excluding the explicit metadata refresh command.
- **Production profile**: Any deployment profile not explicitly designated as a test or supported
  on-premise sandbox profile.
- **Fake SAP server**: A test-only HTTP server bound to a loopback interface.

## Requirements

### Requirement 1: Fixed Service Topology

**User Story:** As an operator, I want the SAP integration limited to two reviewed services so that
the server cannot become a general SAP proxy.

#### Acceptance Criteria

1. THE SYSTEM SHALL define exactly the Supplier Invoice Service and the Operational Accounting
   Service as compile-time service-root constants.
2. WHEN the system resolves service URIs, THE SYSTEM SHALL combine one validated deployment origin
   with only the two fixed relative service roots.
3. THE SYSTEM SHALL NOT accept a service collection, third service, base URL, relative path, entity,
   operation, query string, HTTP method, or header from an MCP argument.
4. WHEN configuration contains a property capable of overriding or extending the fixed service
   topology, THE SYSTEM SHALL reject the configuration.
5. THE SYSTEM SHALL NOT derive MCP tools or resources from SAP metadata.

### Requirement 2: Closed, Secret-Free Configuration

**User Story:** As a security operator, I want a closed deployment schema so that unsafe or secret
configuration fails before any SAP request occurs.

#### Acceptance Criteria

1. THE SYSTEM SHALL accept one SAP origin, an optional SAP client, an authentication selection, an
   opaque credential-provider reference, allowed company codes, bounded resource limits, and two
   snapshot locations.
2. WHEN the optional SAP client is present, THE SYSTEM SHALL require exactly three decimal digits.
3. THE SYSTEM SHALL reject unknown JSON properties at every configuration level.
4. THE SYSTEM SHALL reject duplicate, empty, or malformed allowed company codes.
5. WHEN a requested company code is not in the normalized deployment allow-list, THE SYSTEM SHALL
   reject it before constructing an outbound request.
6. THE SYSTEM SHALL reject credential material in configuration, including passwords, access
   tokens, client secrets, certificate contents, and private keys.
7. THE SYSTEM SHALL reject zero, negative, or policy-exceeding timeout, concurrency, response-byte,
   page-size, and page-count limits.
8. WHEN configuration validation fails, THE SYSTEM SHALL fail startup without making a network
   request or logging secret-bearing values.

### Requirement 3: Safe SAP Origin

**User Story:** As a security operator, I want strict origin validation so that requests cannot be
redirected or smuggled to an attacker-controlled destination.

#### Acceptance Criteria

1. THE SYSTEM SHALL require an absolute origin containing only scheme, host, and optional port.
2. THE SYSTEM SHALL reject origins containing user information, path content other than `/`, query
   strings, fragments, wildcards, encoded traversal, or dot segments.
3. THE SYSTEM SHALL require HTTPS for every non-test deployment.
4. WHEN the explicit test profile uses HTTP, THE SYSTEM SHALL accept only a literal loopback host
   and SHALL reject binding or routing to a non-loopback address.
5. WHEN an outbound response redirects to a different scheme, host, or effective port, THE SYSTEM
   SHALL reject the redirect.
6. THE SYSTEM SHALL NOT forward authorization material across an origin boundary.

### Requirement 4: Authentication Provider Boundary

**User Story:** As an operator, I want credentials resolved through narrow provider contracts so
that secrets do not enter Git, JSON, MCP arguments, or telemetry.

#### Acceptance Criteria

1. THE SYSTEM SHALL define provider contracts for OAuth client credentials and client
   certificates.
2. THE TEST SYSTEM SHALL provide deterministic fake credential providers.
3. WHEN configuration references a credential provider, THE SYSTEM SHALL resolve only a registered
   provider matching the selected authentication scheme.
4. WHEN a production profile selects no authentication, fake authentication, or Basic
   authentication, THE SYSTEM SHALL reject configuration.
5. IF a supported on-premise sandbox requires Basic authentication, THEN THE SYSTEM SHALL isolate it
   behind an explicit non-production provider and SHALL reject it for every other profile.
6. THE SYSTEM SHALL NOT implement a vendor-specific vault in this stage.
7. THE SYSTEM SHALL keep resolved tokens, certificates, and secret material out of serialization,
   logs, test request journals, and exception messages.

### Requirement 5: Bounded HTTP Policy

**User Story:** As an operator, I want all SAP traffic bounded by deployment policy so that remote
responses cannot exhaust local resources.

#### Acceptance Criteria

1. THE SYSTEM SHALL apply the validated request timeout and concurrency limit to every outbound SAP
   request.
2. THE SYSTEM SHALL stop reading a response after the configured response-byte limit.
3. WHEN an operation supports paging, THE SYSTEM SHALL enforce the configured page-size and
   page-count limits.
4. THE SYSTEM SHALL place the optional SAP client under server control and SHALL NOT accept it from
   an MCP argument.
5. WHEN a request is cancelled or exceeds a limit, THE SYSTEM SHALL release concurrency permits and
   dispose response resources.
6. THE SYSTEM SHALL centralize fixed URI construction, redirect policy, and bounded response
   handling for reuse by later SAP operations.

### Requirement 6: Reviewed Metadata Validation

**User Story:** As a reviewer, I want checked-in metadata to prove the exact SAP schema so that
posting and payment evidence are never based on guessed fields.

#### Acceptance Criteria

1. THE SYSTEM SHALL maintain one reviewed snapshot for each fixed service and SHALL bind each
   snapshot to its expected service identity.
2. WHEN parsing metadata, THE SYSTEM SHALL prohibit DTD processing and external XML resolution.
3. THE SYSTEM SHALL reject metadata that exceeds configured byte or structural limits.
4. THE SYSTEM SHALL reject missing, duplicate, swapped, or service-incompatible snapshots.
5. THE SYSTEM SHALL prove that the Supplier Invoice Service contains `A_SupplierInvoice`, the
   reviewed purchase-order-reference deep-create navigation, and the reviewed response keys.
6. THE SYSTEM SHALL prove that the Operational Accounting Service contains the reviewed operational
   item entity and exact reviewed fields for supplier, company code, fiscal year, accounting
   document, clearing status, clearing date, clearing document, currency, and amount.
7. WHEN any required member is absent or incompatible, THE SYSTEM SHALL fail configuration and
   SHALL NOT substitute a similar member or reduce the evidence contract.
8. THE SYSTEM SHALL maintain a deterministic manifest that binds each snapshot to its service
   identity and content digest without containing credentials, tenant URLs, or business records.

### Requirement 7: Metadata-Network-Free Runtime

**User Story:** As an operator, I want normal startup to use only reviewed snapshots so that a
metadata change cannot silently alter runtime behavior.

#### Acceptance Criteria

1. WHEN normal runtime starts, THE SYSTEM SHALL read and validate only checked-in snapshots.
2. WHEN a network handler is configured to fail on use, THE SYSTEM SHALL still complete metadata
   validation during normal startup.
3. THE SYSTEM SHALL NOT fetch `$metadata` as a startup fallback.
4. THE SYSTEM SHALL NOT change the exposed MCP surface from snapshot content.

### Requirement 8: Explicit Metadata Refresh

**User Story:** As an administrator, I want an explicit reviewable refresh command so that metadata
changes are deliberate and atomic.

#### Acceptance Criteria

1. WHEN the administrator invokes the metadata refresh command, THE SYSTEM SHALL request
   `$metadata` for both and only the two fixed service roots.
2. THE SYSTEM SHALL apply safe-origin, authentication, timeout, concurrency, redirect, and
   response-byte policies to metadata requests.
3. THE SYSTEM SHALL stream candidates to bounded temporary storage and validate both candidates
   before replacing either reviewed snapshot.
4. WHEN either download or validation fails, THE SYSTEM SHALL leave both reviewed snapshots
   unchanged.
5. THE SYSTEM SHALL produce a deterministic, secret-safe review diff before replacement.
6. WHEN review acceptance is not explicitly supplied, THE SYSTEM SHALL not replace either
   snapshot.
7. WHEN replacement of either snapshot fails, THE SYSTEM SHALL restore the previous pair or fail
   without exposing a mixed snapshot set.
8. WHEN refresh succeeds, THE SYSTEM SHALL update both snapshots and their manifest as one logical
   operation.

### Requirement 9: Loopback Fake SAP Server

**User Story:** As a developer, I want a strict synthetic SAP test server so that outbound behavior
can be verified without live SAP access.

#### Acceptance Criteria

1. THE TEST SYSTEM SHALL bind the fake SAP server to a loopback interface on an ephemeral port.
2. THE TEST SYSTEM SHALL expose only the two fixed `$metadata` routes, supplier-invoice CSRF token
   acquisition, one supplier-invoice POST route, and bounded GET access to the reviewed operational
   accounting entity.
3. WHEN any unlisted path, method, alternate casing, traversal, third service, or unbounded query is
   requested, THE TEST SYSTEM SHALL reject it deterministically.
4. THE TEST SYSTEM SHALL use only synthetic invoices, suppliers, purchase orders, payments, tokens,
   and SAP-style errors.
5. THE TEST SYSTEM SHALL capture exact method, escaped path, query, selected non-secret headers,
   bounded body, and call count for assertions.
6. THE TEST SYSTEM SHALL NOT record authorization headers, credentials, certificates, tokens, or
   other secret material.

### Requirement 10: Stage Boundaries and Delivery Evidence

**User Story:** As a maintainer, I want Stage 3 narrowly scoped and verifiable so that later business
behavior is not implemented prematurely.

#### Acceptance Criteria

1. THE SYSTEM SHALL NOT implement supplier-invoice posting behavior, recently-paid invoice query
   behavior, MCP tools, MCP resources, or live sandbox tests in normal CI during this stage.
2. WHEN Stage 3 is complete, restore, build, test, and format verification SHALL succeed without
   weakening warnings, analyzers, validation, XML protections, or security tests.
3. THE REPOSITORY SHALL contain no committed credentials, live tenant data, general service
   registry, or arbitrary OData transport surface.
4. THE IMPLEMENTATION PULL REQUEST SHALL carry `narrative-required` and the exact Narrative Context,
   Narrative Decision, and Narrative Consequences headings.
5. WHEN reviewed target-release metadata is unavailable or lacks a required member, IMPLEMENTATION
   SHALL stop and report the evidence gap.
