# Plan 01 — Solution scaffold and invoice contracts

Sources:

- `SAPProxyMCPServerBuilder/prompts/00-reusable-contract.md`
- `SAPProxyMCPServerBuilder/prompts/01-solution-scaffold-and-invoice-contracts.md`

Status: planning only. This plan does not scaffold the solution, install packages, run restore, or
apply either source prompt.

## Objective

Create the smallest .NET 10 solution foundation and immutable, closed, deterministic contracts for
the three requested business capabilities, without contacting SAP or exposing MCP.

## Preconditions

- Prompt 00 has been acknowledged as the governing contract.
- Inspect repository instructions, branch, existing files, and working-tree changes.
- Verify the installed .NET SDK and the currently supported .NET 10 feature band.
- Consult current primary documentation before selecting unstable SDK or package details.
- Confirm the repository contains no existing solution structure that must be preserved or
  migrated.

## Planned actions

1. Define the repository scaffold:
   - Pin the supported .NET 10 SDK feature band in `global.json`.
   - Add `Directory.Build.props` with nullable reference types, deterministic builds, analyzers,
     and warnings as errors.
   - Add central package management in `Directory.Packages.props`.
   - Add and check in the NuGet lock file.
   - Add `.editorconfig`, an appropriate `.gitignore`, and an MIT licence.
2. Create the solution and four projects:
   - `src/SapInvoiceMcp.Core`
   - `src/SapInvoiceMcp.Sap`
   - `src/SapInvoiceMcpServer`
   - `test/SapInvoiceMcp.Tests`
3. Establish project references so contracts remain in the core layer and no SAP or MCP behavior
   leaks into this stage.
4. Design immutable JSON-compatible types for:
   - `PurchaseOrderSupplierInvoiceDraft`
   - Supplier-invoice header and PO-reference line
   - Decimal amount paired with an ISO currency code
   - `SupplierInvoicePostingPlan`
   - `SupplierInvoiceConfirmation`
   - `PostedSupplierInvoice`
   - `RecentPaidInvoicesQuery`
   - `PaidSupplierInvoice`
   - Clearing evidence
   - Normalized SAP error
   - Caller and tenant identity
   - Authorization decision
   - Audit outcome
   - `OntologySchemaDocument`
5. Model identities explicitly:
   - Invoice identity:
     `(SupplierInvoice, FiscalYear)`.
   - Accounting identity:
     `(CompanyCode, FiscalYear, AccountingDocument, AccountingDocumentItem)`.
6. Keep contracts closed and domain-specific:
   - Reject unknown JSON fields.
   - Provide no extension-data/property-bag escape hatch.
   - Include no arbitrary destination, service, query, path, method, header, entity, operation,
     caller-supplied role, or credential fields.
7. Add deterministic JSON serialization:
   - Stable ordinal property ordering.
   - Stable collection ordering where schema output requires it.
   - Normalized line endings.
   - No timestamps, randomness, machine paths, hostnames, or environment-derived values in
     generated schema artifacts.
8. Add focused tests for:
   - Stable invoice and accounting identities.
   - Decimal and ISO currency validation, including boundary and rejection cases.
   - Closed JSON contracts and unknown-field rejection.
   - Byte-identical repeated serialization.
   - Absence of arbitrary destination, raw OData, credential, role, and extensible property-bag
     fields.
9. Review the diff for accidental SAP calls, metadata acquisition, MCP packages, posting logic,
   payment queries, Docker assets, workflows, or other later-stage functionality, and remove any
   such scope expansion.

## Planned verification

Run, in order, only after implementation:

```bash
dotnet restore --locked-mode
dotnet build --no-restore
dotnet test --no-build
dotnet format --verify-no-changes
```

Confirm:

- Restore succeeds from the checked-in lock file.
- Build succeeds with zero warnings.
- All positive, rejection, closure, and determinism tests pass.
- Formatting has no changes.
- A repository search finds none of the prohibited generic transport or credential-bearing
  contract fields.

## Completion report

Report:

- Files added or changed and the responsibility of each project.
- Exact SDK and centrally pinned package versions, with primary-source rationale.
- Commands run and their results.
- Contract and serialization assumptions.
- Remaining risks, especially any contract detail deferred until reviewed SAP metadata exists.

Create a focused local commit only when the implementation prompt is actually being applied and
commit authorization is present. Do not push.

## Stop conditions

- Stop if the supported .NET 10 SDK or package versions cannot be verified.
- Stop rather than add MCP, SAP transport, live metadata, posting, payment-query, Docker, or
  workflow behavior.
- Stop if deterministic serialization would depend on environment data or unordered inputs that
  have not been normalized.
- Do not proceed to Prompt 02 unless every acceptance command succeeds without weakening warnings,
  validation, or tests.
