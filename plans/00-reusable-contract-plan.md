# Plan 00 — Adopt the reusable contract

Source: `SAPProxyMCPServerBuilder/prompts/00-reusable-contract.md`

Status: planning only. This plan does not apply the reusable contract or make implementation
changes.

## Objective

Establish the reusable contract as the governing scope, architecture, security, and evidence
baseline for every later implementation stage. Prompt 00 is a constraint-setting prompt rather
than an implementation stage, so completing it should produce an explicit acknowledgement and a
stage checklist, not product code.

## Preconditions

- Confirm the working repository is the consumer repository, not
  `SAPProxyMCPServerBuilder`.
- Inspect repository instructions, current files, branch, and working-tree state.
- Preserve existing user changes.
- Confirm no SAP credentials, production payloads, or environment-specific secrets are present or
  needed.

## Planned actions

1. Record the exact allowed product surface:
   - Four tools:
     `sap_plan_supplier_invoice`, `sap_post_supplier_invoice`,
     `sap_list_recently_paid_invoices`, and `sap_get_ontology_schema`.
   - One read-only resource: `sap-invoice://ontology-schema`.
   - Three business capabilities only: PO-backed supplier-invoice plan/post, recently cleared
     invoice lookup, and deterministic ontology reporting.
2. Record the fixed technical boundaries:
   - .NET 10 LTS, C#, ASP.NET Core, and the stable official MCP C# SDK.
   - Local stdio and authenticated stateless Streamable HTTP at `/mcp`.
   - Exactly the two named SAP OData V2 service roots.
   - No caller-controlled SAP destination, URL, path, entity, operation, query, method, header, or
     credential.
3. Convert the non-negotiable architecture into a reusable checklist that is reviewed before and
   after every later stage.
4. Convert the security rules into explicit review gates:
   - Typed validation, caller authorization, and plan-before-execute confirmation for posting.
   - CSRF handling and exactly one non-retried outbound posting request.
   - Clearing evidence, rather than invoice status, as the definition of paid.
   - Bounded lookback, projection, paging, and response size for paid-invoice reads.
   - No secrets, tokens, cookies, certificates, business payloads, or payment records in Git or
     telemetry.
5. Convert exclusions into negative-test and review requirements, including the prohibition on
   generic SAP/OData, RFC, BAPI, SOAP, SQL, ABAP, metadata-driven tools, and unsupported invoice
   operations.
6. Define the evidence expected from every implementation stage:
   - Success, rejection, authorization, and boundary tests.
   - Fake SAP assertions for exact method, path, query, headers, body, and call count.
   - Formatting, build, test, schema, and security checks appropriate to that stage.
   - A report of changed files, commands, results, assumptions, and remaining risks.
7. Establish the metadata stop rule: if reviewed SAP metadata lacks a required posting or clearing
   field, stop and report incompatibility rather than guessing or weakening the definition.
8. Acknowledge that each later prompt must be handled as a separate bounded stage and must not
   implement functionality belonging to a later prompt.

## Evidence of completion

- A written acknowledgement restates the exact allowed tools, resource, service roots, and
  prohibited generic capabilities.
- The reusable checklist covers architecture, security, privacy, testing, evidence, and stop
  conditions.
- No source code, dependencies, SAP calls, credentials, commits, pushes, or repository settings
  are changed merely to adopt Prompt 00.

## Stop conditions

- Stop if the selected workspace is the builder repository instead of the consumer repository.
- Stop if repository instructions conflict with the contract and request direction.
- Stop if completing a later stage would require guessing unstable SDK or SAP metadata details.
- Do not advance to Prompt 01 until the contract and safety boundaries have been explicitly
  acknowledged.
