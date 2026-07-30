# Plan 03 — Fixed SAP service configuration

Sources:

- `SAPProxyMCPServerBuilder/prompts/00-reusable-contract.md`
- `SAPProxyMCPServerBuilder/prompts/03-fixed-sap-service-configuration.md`

Status: planning only. This plan does not implement SAP configuration, fetch or check in metadata,
start a fake SAP server, add credentials, run acceptance commands, commit, push, or apply either
source prompt.

## Objective

Add secret-free, closed configuration for exactly the two approved SAP OData V2 services; validate
their reviewed metadata snapshots; and provide bounded metadata-refresh administration and a
loopback-only fake SAP server for executable tests. Runtime startup must use checked-in metadata
only and must not expose MCP or general-purpose SAP/OData behavior.

## Current repository baseline

- Prompt 01 has established `SapInvoiceMcp.Core`, `SapInvoiceMcp.Sap`,
  `SapInvoiceMcpServer`, and `SapInvoiceMcp.Tests`.
- `SapInvoiceMcp.Sap` currently references only `SapInvoiceMcp.Core` and contains no transport or
  configuration implementation.
- `SapInvoiceMcpServer` references the Core and SAP projects but has no executable entry point.
- The test project currently references only Core, so this stage will need an explicit reference
  to SAP and, if the administrative command is tested through its process boundary, the server
  project.
- Project Narrative is installed. This stage changes fixed SAP service paths and is therefore
  decision-bearing under `AGENTS.md`.

## Preconditions and decisions to resolve from evidence

- Prompt 02 has been published and merged, including the required repository settings and the
  exact `narrative-required` label.
- The working tree, branch, repository instructions, central package versions, and existing
  generated Narrative artifacts have been inspected and preserved.
- Obtain representative `$metadata` documents from an authorized target SAP release through the
  administrative command, never from runtime startup. Do not invent SAP field or navigation names.
- Review and approve the exact supplier-invoice response keys, PO-reference navigation, operational
  item entity, and clearing fields present in those documents. If the release lacks any required
  evidence, stop rather than substitute a similar field.
- Decide the supported on-premise sandbox profile, if any, before representing Basic
  authentication. Omit Basic entirely unless that requirement is evidenced; production examples
  must never select it.
- Keep all fixtures synthetic and ensure no downloaded metadata contains tenant URLs, credentials,
  business records, or other environment-specific secrets before check-in.

## Planned design

### 1. Closed deployment configuration

Add typed options in `SapInvoiceMcp.Sap` for one deployment-level SAP origin and:

- optional SAP client constrained to exactly three decimal digits;
- an explicit environment/profile classification that distinguishes production from the
  loopback test profile and any approved on-premise sandbox;
- an authentication scheme and opaque credential-provider reference, never credential material;
- a non-empty allow-list of company codes;
- positive, bounded request timeout, concurrency, response-byte, page-size, and page-count limits;
- paths to the two reviewed metadata snapshots; and
- no user-configurable service collection, service root, entity, operation, query, method, or
  header.

Use a closed JSON configuration reader that rejects unknown properties at every level. Resolve the
two service URIs solely by combining the validated origin with constants:

```text
/sap/opu/odata/sap/API_SUPPLIERINVOICE_PROCESS_SRV
/sap/opu/odata/sap/API_OPLACCTGDOCITEMCUBE_SRV
```

Validation will reject:

- any configuration shape capable of adding a third service;
- URL user information, fragments, query strings, wildcard hosts, traversal, non-rooted service
  paths, and caller-controlled origins or paths;
- HTTP except when the origin is a literal loopback host in the explicit test profile;
- `None` authentication in production and Basic authentication outside an evidenced on-premise
  sandbox profile;
- secrets, tokens, passwords, certificate contents, or private keys embedded in JSON or URLs;
- missing or unregistered credential-provider references;
- duplicate, malformed, empty, or caller-unapproved company codes; and
- zero, negative, or over-policy resource limits.

Represent company-code authorization as a comparison against the normalized deployment allow-list,
not as authority supplied by an MCP argument.

### 2. Authentication and secret-provider boundary

Define narrow provider contracts for:

- OAuth 2.0 client-credentials access-token acquisition;
- client-certificate retrieval/signing material; and
- deterministic fake credentials used only by tests.

Configuration selects a registered provider by opaque reference. Provider results remain in memory
for the minimum required lifetime, are excluded from serialization and logging, and are not
accepted through the generic JSON configuration document. Do not implement a vendor-specific vault,
interactive login, or production credential store in this stage.

If Basic authentication is evidenced as necessary for a supported sandbox, isolate it behind an
explicit non-production provider contract and add rejection tests proving that production and
default examples cannot select it.

### 3. Fixed URI and bounded HTTP policy

Centralize outbound request creation in `SapInvoiceMcp.Sap` so both metadata administration and
later runtime clients inherit:

- the fixed deployment origin and fixed service roots;
- optional SAP client injection under server control;
- timeout, concurrency, response-byte, page-size, and page-count limits;
- redirect handling that either disables redirects or validates every redirect target as the same
  scheme, host, and effective port before following it;
- no credential forwarding across origins; and
- safe disposal/cancellation behavior.

Do not implement invoice posting or recently-paid query semantics in this stage. The fake endpoints
exist to prove the transport boundary and support later stages, not to expose those operations yet.

### 4. Reviewed metadata snapshots

Add one checked-in snapshot per fixed service under a clearly owned directory such as
`src/SapInvoiceMcp.Sap/Metadata/`, plus a deterministic manifest containing only reviewable,
non-secret facts such as service identity and content hash.

Implement a metadata validator that:

- parses XML with DTD processing prohibited and external resolution disabled;
- applies input-size and structural limits;
- binds each snapshot to its expected fixed service, rejecting swaps and duplicates;
- proves `API_SUPPLIERINVOICE_PROCESS_SRV` contains `A_SupplierInvoice`, the reviewed
  PO-reference deep-create navigation, and the reviewed response keys;
- proves `API_OPLACCTGDOCITEMCUBE_SRV` contains the reviewed operational item entity and exact
  fields needed for supplier, company code, fiscal year, accounting document, clearing status,
  clearing date, clearing document, currency, and amount; and
- fails closed on absent, ambiguous, renamed, or incompatible required members.

Runtime configuration validation will load and validate these local snapshots without making a
network request. It will not infer tools, resources, entities, or alternative fields from metadata.

### 5. Explicit metadata-refresh command

Add an administrative command to `SapInvoiceMcpServer` (or a narrowly scoped companion executable
if process separation is needed) whose explicit verb refreshes metadata for both and only the two
fixed roots.

The command will:

1. Load the same closed, secret-free deployment configuration and resolve credentials through the
   provider boundary.
2. Issue bounded `GET` requests to `<fixed-root>/$metadata`.
3. Enforce HTTPS except for the explicit loopback fake profile and reject cross-origin redirects.
4. Stream into bounded temporary files without logging response content or credentials.
5. Validate both candidates completely before replacing either reviewed snapshot.
6. Show a human-reviewable diff with secret-safe paths and deterministic output.
7. Require explicit review/acceptance before replacement, then replace both snapshots atomically
   as one logical operation with rollback on partial failure.

Normal server startup must have no code path that invokes this command or fetches `$metadata`.

### 6. Loopback fake SAP server

Implement a test-only loopback HTTP server with an ephemeral port and a strict route table exposing
only:

- `GET` for each fixed `/$metadata`;
- CSRF token acquisition for the supplier-invoice service;
- one `POST` to
  `.../API_SUPPLIERINVOICE_PROCESS_SRV/A_SupplierInvoice`; and
- bounded `GET` on the single reviewed operational-accounting entity.

Use only synthetic invoices, suppliers, purchase orders, payments, tokens, and SAP-style errors.
Capture request method, escaped path, query, selected headers, bounded body, and call count for
assertions without capturing credentials. Return a deterministic rejection for every other route,
including alternate casing, traversal, extra services, unbounded queries, and unsupported methods.
The fake server must be impossible to bind to a non-loopback interface.

## Planned file-level work

- Add configuration, validation, fixed service constants, provider abstractions, HTTP policy, and
  metadata parsing/validation beneath `src/SapInvoiceMcp.Sap/`.
- Add the explicit metadata-refresh entry point and composition beneath
  `src/SapInvoiceMcpServer/`, without adding MCP packages or runtime MCP tools.
- Add two reviewed, sanitized metadata snapshots and their deterministic manifest beneath the SAP
  project.
- Extend `test/SapInvoiceMcp.Tests/` with SAP/server project references, fake-server infrastructure,
  synthetic metadata, and focused configuration, XML, transport, refresh, and startup tests.
- Update centrally managed packages and lock files only if implementation demonstrates a necessary
  dependency; prefer framework-provided HTTP, XML, options, and hosting APIs.
- Update non-generated documentation only where required to explain secret-free example
  configuration and the offline review workflow. Never hand-edit `Narrative.md`.

## Planned executable evidence

Add tests proving:

- exactly two service roots resolve byte-for-byte to the required relative paths;
- a third service and every caller-controlled origin/path mechanism are structurally impossible or
  rejected;
- URL user information, fragments, queries, wildcards, traversal, unsafe HTTP, cross-origin
  redirects, secrets, unknown properties, invalid SAP clients, bad limits, and invalid auth/profile
  combinations fail;
- company-code normalization accepts configured codes and rejects unapproved codes;
- production cannot use `None`, fake, or Basic authentication;
- fake OAuth and certificate providers can be selected without serializing their secret values;
- hostile XML, DTDs, external entities, oversized metadata, swapped snapshots, and missing or
  substituted required SAP members fail;
- valid reviewed snapshots prove every posting and clearing member required by the prompt;
- startup succeeds from checked-in snapshots with a network handler that fails the test if called;
- the refresh command requests exactly two `/$metadata` paths, enforces limits, prints a stable
  review diff, and leaves both prior files intact on download, validation, or replacement failure;
- the fake server records exact allowed requests and rejects every unlisted route; and
- repository searches find no committed credentials, live tenant data, arbitrary service registry,
  or newly exposed MCP surface.

After implementation, run in order:

```bash
dotnet restore --locked-mode
dotnet build --no-restore
dotnet test --no-build
dotnet format --verify-no-changes
```

Also run the repository's Narrative validator and targeted secret/configuration searches supported
at execution time. Record exact commands and truthful results; do not weaken limits, analyzers,
tests, XML protections, or warnings to obtain a pass.

## Pull request and Narrative handling

This implementation is decision-bearing because it fixes the SAP service paths and rejects a
general SAP registry.

- Create a focused local implementation commit only when Prompt 03 is actually applied and commit
  authorization is present.
- Do not push or open a pull request unless explicitly requested.
- The implementation pull request must carry `narrative-required`.
- If a pull-request body is supplied, it must include the exact headings
  `## Narrative Context`, `## Narrative Decision`, and `## Narrative Consequences`.
- Under those headings, record why the server permits exactly the supplier-invoice and operational
  accounting services instead of becoming a general SAP registry, and the operational consequence
  that metadata changes require an explicit reviewed refresh.
- After merge, review and merge the automation-created narrative proposal without
  `narrative-required`.

## Completion report

Report:

- configuration schema, fixed constants, provider boundaries, and enforced resource limits;
- the provenance/review status and hashes of both metadata snapshots without exposing tenant data;
- exact reviewed SAP entity, navigation, key, and field names validated;
- fake-server routes and representative rejection coverage;
- proof that startup performed no metadata network access;
- files changed, dependency/lock-file changes, commands run, and results;
- assumptions, unsupported SAP releases/profiles, and remaining risks; and
- local commit status, with no claim that a push, label, pull request, or Narrative proposal exists
  unless verified.

## Stop conditions

- Stop if Prompt 02 is not merged or the required Narrative repository setup is incomplete.
- Stop if authorized, reviewable metadata for the target SAP release is unavailable.
- Stop if either snapshot lacks a required posting, response-key, operational-item, or clearing
  member; do not guess, alias, or silently weaken the evidence contract.
- Stop if metadata contains secrets, live business data, or tenant-specific material that cannot be
  safely removed without changing its schema evidence.
- Stop if supporting a requested authentication profile would require embedding credentials,
  weakening production defaults, or implementing a vendor-specific vault.
- Stop if atomic two-snapshot replacement and rollback cannot be made reliable on the supported
  platforms.
- Do not add invoice-posting behavior, payment-query behavior, MCP tools/resources, live sandbox
  tests in normal CI, or any third/general SAP service.
