# Plan 02 — Adopt Project Narrative

Sources:

- `SAPProxyMCPServerBuilder/prompts/00-reusable-contract.md`
- `SAPProxyMCPServerBuilder/prompts/02-adopt-project-narrative.md`

Status: planning only. This plan does not download or run the Narrative installer, edit repository
governance files, change GitHub settings or labels, commit, push, or merge anything.

## Objective

Mechanically install and validate Project Narrative before implementation decisions are made about
invoice posting, payment evidence, or ontology reporting. Preserve Narrative as a deterministic,
review-first decision-history mechanism without inventing rationale from code or diffs.

## Preconditions

- Prompt 01 has been implemented and all of its acceptance checks pass.
- Prompt 00 remains the governing contract.
- Inspect repository instructions, branch, remote, working tree, existing `.github` files, and any
  existing Narrative configuration or artifacts.
- Confirm Node.js and npm satisfy the builder guide prerequisites.
- Confirm network/download authorization before retrieving the current Narrative package.
- Treat the current upstream `install.md` as authoritative at execution time; do not rely on a
  cached or remembered installer contract.

## Planned actions

1. Read the current `install.md` in `jamiemitchellconsultants/Narrative` in full before editing or
   invoking the installer.
2. Compare its current contract with this stage. If they materially conflict, stop and report the
   conflict rather than improvising.
3. From the consumer repository root, run the installer exactly as specified:

   ```bash
   npx --yes --package=github:jamiemitchellconsultants/Narrative narrative install
   ```

4. Inspect every generated or changed file before further edits.
5. Preserve any existing pull-request template:
   - Do not overwrite it.
   - If required, add exactly these headings without changing spelling:
     `## Narrative Context`, `## Narrative Decision`, and
     `## Narrative Consequences`.
6. Set the title to `SAP Proxy MCP Server Narrative` only through a supported Narrative
   configuration mechanism.
7. Do not hand-edit `Narrative.md`; treat fragments as authoritative and the compiled document as
   a generated projection.
8. Verify configuration, preamble, compiled narrative, workflows, and pull-request template were
   installed as required.
9. Check that workflows and the pull-request template use the exact label
   `narrative-required` and the exact three section headings.
10. Document the two-pull-request lifecycle without inventing project rationale:
    - A meaningful implementation pull request carries `narrative-required` and explicit Context,
      Decision, and Consequences.
    - After merge, automation opens a separate narrative proposal.
    - Review and merge the narrative proposal without `narrative-required` to prevent recursion.
11. Identify later decision-bearing changes explicitly: fixed service paths, invoice payload,
    definition of paid, lookback limit, exposed MCP tools, and ontology contract.
12. Run the validator exactly as specified:

    ```bash
    npx --yes --package=github:jamiemitchellconsultants/Narrative narrative check
    ```

13. Review the diff for generated rationale or accidental product implementation. Keep the
    bootstrap mechanical.

## Planned verification

Confirm:

- Narrative configuration, preamble, generated narrative, workflows, and pull-request template
  exist.
- `narrative check` exits with code zero.
- Workflow and template label text is exactly `narrative-required`.
- All three headings match exactly in workflows/template expectations.
- `Narrative.md` matches the fragment-derived projection and was not manually authored.
- No rationale was inferred or invented.
- The installation pull request is not assigned `narrative-required`.

## Manual repository follow-ups

Surface these actions exactly and do not claim them complete without verification:

1. Enable read/write Actions workflow permissions and allow GitHub Actions to create and approve
   pull requests.
2. Create the repository label named exactly `narrative-required`.
3. Commit and merge the scaffolded files to the default branch before Prompt 3.

The first installation cannot be captured by the workflow it installs. Create a focused local
bootstrap commit only when Prompt 02 is actually being applied and commit authorization is present.
Do not push automatically.

## Completion report

Report:

- The upstream installer contract consulted.
- Files generated and any minimal preservation edits made to an existing PR template.
- Installer and validator commands with truthful results.
- Which GitHub settings and label actions were verified, changed, or remain manual.
- Confirmation that the installation PR is unlabelled.
- The two-pull-request lifecycle and the requirement to stop after the bootstrap.

## Stop conditions

- Stop if the current installer contract cannot be read or conflicts materially with the prompt.
- Stop rather than reconstruct generated files from memory or overwrite an existing PR template.
- Stop if `narrative check` fails; report the failure without weakening validation.
- Stop if setting the requested title would require hand-editing generated output.
- Pause the learning sequence after the local bootstrap is ready. Do not proceed to Prompt 03
  until the learner explicitly publishes and merges the installation.
