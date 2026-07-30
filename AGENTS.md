# Repository agent instructions

## Project Narrative

`Narrative.md` is generated and must never be hand-edited. Edit the authoritative fragment under
`narrative/entries/` and run the supported Narrative compile command instead.

A decision-bearing pull request requires both:

- the label `narrative-required`; and
- these three headings in its body, spelled exactly:
  - `## Narrative Context`
  - `## Narrative Decision`
  - `## Narrative Consequences`

The maintenance workflow fires on the merge event only. A missing label makes it exit silently;
missing sections when the label is present make it fail visibly. Neither condition can be repaired
after merge: labelling a merged pull request does nothing, and a missed entry must be written by
hand as a fragment.

Supplying a pull-request body replaces the repository template wholesale. When supplying a body,
include the three required sections explicitly.

A narrative-only pull request must not carry `narrative-required`, because doing so would
recursively create an entry about maintaining the narrative.

An accepted entry must never be rewritten to imply that a later framing existed from the start.
Record a reversal as a new entry with kind `correction` that cites the original entry by slug.

The Narrative lifecycle uses two pull requests:

1. A meaningful project pull request carries `narrative-required` and explicit Context, Decision,
   and Consequences.
2. After it merges, automation opens a separate narrative proposal.
3. Review and merge that proposal without `narrative-required`.

Changes to the fixed SAP service paths, supplier-invoice payload, definition of paid, lookback
limit, exposed MCP tools, or ontology contract are decision-bearing.
