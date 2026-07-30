# Implementation Plan

This task list implements the approved requirements and design only. Do not begin tasks while the
specification is under review. Do not implement Prompt 03 merely by opening these files.

- [ ] 1. Confirm Stage 3 prerequisites and evidence
  - [ ] 1.1 Verify Prompt 02 is merged and Narrative repository settings and the exact
    `narrative-required` label are present.
  - [ ] 1.2 Inspect the working tree, project references, central package versions, lock files, and
    repository instructions.
  - [ ] 1.3 Record approved numeric defaults and ceilings for timeout, concurrency, response bytes,
    page size, and page count.
  - [ ] 1.4 Identify the authorized target SAP release and the approved way to acquire both
    `$metadata` documents.
  - [ ] 1.5 Decide whether a supported on-premise sandbox requires Basic authentication; otherwise
    record Basic as unsupported.
  - _Requirements: 2, 4, 5, 6, 10_

- [ ] 2. Implement the fixed service and configuration model
  - [ ] 2.1 Add immutable constants for exactly the two approved relative service roots.
  - [ ] 2.2 Add closed JSON configuration records for origin, client, profile, authentication
    reference, company codes, limits, and snapshot locations.
  - [ ] 2.3 Add strict deserialization that rejects unknown properties at every level.
  - [ ] 2.4 Add origin validation for scheme, authority-only shape, user information, fragments,
    queries, wildcards, traversal, and loopback-only HTTP.
  - [ ] 2.5 Add SAP client, company-code normalization, profile/authentication, snapshot-path, and
    resource-limit validation.
  - [ ] 2.6 Produce an immutable resolved deployment containing exactly two fixed service URIs.
  - [ ] 2.7 Add unit tests for every valid boundary and rejection category, including attempts to
    configure a third service or arbitrary path.
  - _Requirements: 1, 2, 3_

- [ ] 3. Implement credential-provider boundaries
  - [ ] 3.1 Add narrow OAuth client-credentials and client-certificate provider contracts with
    disposable secret leases.
  - [ ] 3.2 Add an opaque provider registry that validates scheme/reference compatibility.
  - [ ] 3.3 Add deterministic fake providers in the test project only.
  - [ ] 3.4 If Task 1 proves Basic is required, add an explicitly sandbox-only provider boundary;
    otherwise add rejection tests showing it is unsupported.
  - [ ] 3.5 Add tests proving production rejects none, fake, and Basic authentication and proving
    secrets are absent from serialization, exceptions, and logs.
  - _Requirements: 2, 4_

- [ ] 4. Implement the bounded SAP HTTP policy
  - [ ] 4.1 Add centralized request construction from the resolved origin and fixed service
    descriptor.
  - [ ] 4.2 Add server-controlled optional SAP client placement.
  - [ ] 4.3 Enforce timeout, concurrency, response-byte, page-size, and page-count policy with
    cancellation-safe cleanup.
  - [ ] 4.4 Disable automatic redirects and reject any manually processed redirect whose scheme,
    host, or effective port differs.
  - [ ] 4.5 Ensure authorization material is applied only after target validation and never
    forwarded across origins.
  - [ ] 4.6 Add tests for timeout, cancellation, concurrency release, oversized responses,
    cross-origin redirects, and credential non-forwarding.
  - _Requirements: 3, 4, 5_

- [ ] 5. Acquire and review target-release metadata
  - [ ] 5.1 Build the minimum explicit download path needed to fetch `$metadata` for both and only
    the fixed roots into bounded temporary files.
  - [ ] 5.2 Retrieve both documents only from the authorized target and sanitize them without
    altering schema evidence.
  - [ ] 5.3 Review and record the exact supplier-invoice entity, PO-reference navigation, response
    keys, operational item entity, and required clearing/property names and types.
  - [ ] 5.4 Stop and report incompatibility if any required member is absent; do not alias a similar
    field or weaken the evidence contract.
  - [ ] 5.5 Confirm snapshots contain no tenant URL, credential, live business data, or other
    environment-specific material.
  - _Requirements: 6, 8, 10_

- [ ] 6. Implement secure metadata validation and checked-in snapshots
  - [ ] 6.1 Add DTD-prohibited, resolver-free, bounded XML parsing for namespace-qualified CSDL.
  - [ ] 6.2 Add service identity binding and exact typed evidence checks derived from Task 5.
  - [ ] 6.3 Add the two reviewed snapshots and a deterministic digest manifest.
  - [ ] 6.4 Validate snapshot paths, service identity, digest, entity/type role, navigation, keys,
    required properties, and compatible property types.
  - [ ] 6.5 Add negative fixtures for DTDs, external entities, oversize/deep XML, swapped or
    duplicate snapshots, bad digests, and each missing, renamed, duplicated, or type-changed member.
  - [ ] 6.6 Add deterministic manifest and repeated-validation tests.
  - _Requirements: 6_

- [ ] 7. Implement metadata-network-free runtime startup
  - [ ] 7.1 Compose configuration, provider resolution, manifest verification, and local snapshot
    validation into an immutable runtime-ready state.
  - [ ] 7.2 Keep normal startup separate from the administrative refresh command.
  - [ ] 7.3 Add a startup test with an HTTP handler that throws if any network request is attempted.
  - [ ] 7.4 Add tests proving metadata does not create tools, resources, services, or alternative
    field mappings.
  - _Requirements: 1, 7_

- [ ] 8. Complete the explicit metadata refresh command
  - [ ] 8.1 Add a clearly named administrative command that requests the two fixed
    `/$metadata` paths and no others.
  - [ ] 8.2 Validate both downloaded candidates before modifying reviewed files.
  - [ ] 8.3 Generate a bounded deterministic review diff with stable file order, normalized line
    endings, relative paths, and no secrets or timestamps.
  - [ ] 8.4 Require explicit acceptance before replacement.
  - [ ] 8.5 Implement and document an atomic generation-switch or pair-replacement protocol with
    rollback.
  - [ ] 8.6 Add failure-injection tests proving download, validation, review decline, and replacement
    failures preserve the prior complete pair.
  - [ ] 8.7 Add a success test proving both snapshots and the manifest move to one consistent new
    generation.
  - _Requirements: 3, 5, 6, 8_

- [ ] 9. Implement the loopback fake SAP server
  - [ ] 9.1 Bind a test-only server to a literal loopback address and ephemeral port.
  - [ ] 9.2 Add only the two metadata routes, exact CSRF acquisition route, one
    `A_SupplierInvoice` POST route, and bounded operational-item GET route.
  - [ ] 9.3 Populate all responses with deterministic synthetic SAP metadata, invoices, suppliers,
    purchase orders, payments, tokens, and errors.
  - [ ] 9.4 Add a size-bounded, secret-filtered request journal for method, escaped path, query,
    allow-listed headers, body, and call count.
  - [ ] 9.5 Add exact-path tests and rejection tests for all other methods, paths, casing variants,
    traversal, third services, and unbounded queries.
  - [ ] 9.6 Prove the server cannot bind to or advertise a non-loopback interface.
  - _Requirements: 3, 5, 9_

- [ ] 10. Verify scope, security, and repository quality
  - [ ] 10.1 Search for committed credential material, tenant URLs, live business data, arbitrary
    service registries, generic OData inputs, and newly exposed MCP surface.
  - [ ] 10.2 Verify no supplier-invoice posting logic or recently-paid query logic was implemented.
  - [ ] 10.3 Run `dotnet restore --locked-mode`.
  - [ ] 10.4 Run `dotnet build --no-restore` and require zero warnings.
  - [ ] 10.5 Run `dotnet test --no-build`.
  - [ ] 10.6 Run `dotnet format --verify-no-changes`.
  - [ ] 10.7 Run the repository Narrative validator and review the complete diff.
  - [ ] 10.8 Record exact commands, results, snapshot provenance and hashes, reviewed field names,
    assumptions, unsupported profiles/releases, and remaining risks.
  - _Requirements: 10_

- [ ] 11. Prepare the decision-bearing delivery
  - [ ] 11.1 Create a focused local commit only when Prompt 03 implementation has been explicitly
    authorized.
  - [ ] 11.2 Prepare a pull-request body containing the exact headings `## Narrative Context`,
    `## Narrative Decision`, and `## Narrative Consequences`.
  - [ ] 11.3 Record why exactly two fixed services are used instead of a general SAP registry and
    why metadata refresh is explicit and reviewed.
  - [ ] 11.4 Apply `narrative-required` to the implementation pull request.
  - [ ] 11.5 Do not push, open, label, or merge a pull request unless explicitly requested.
  - _Requirements: 10_
