# ADR-010 · Reporting and Timezone Strategy

**Status** — Proposed

**Relevant requirements** — Q52, Q53, Q54, Q55, Q56, Q57, Q58, Q59, Q66, Q67

## Context

Reassignment splits ownership intervals and daily Melbourne ranges do not always last 24 hours.

**Decision drivers** — Reproducibility, explainable denominators, bounded SQL and accessibility.

## Options considered

Browser aggregation, server SQL projections or a warehouse.

## Recommended decision

Use SQL Server snapshot projections over UTC data with separately converted Melbourne boundaries. Review unspecified cohort choices with product.

**Rationale** — The operational model already stores the events needed for MVP measures.

## Consequences

- **Positive** — Explainable SQL fixtures and minimal duplication.
- **Negative** — Reporting competes with operational reads.
- **Risks** — Retention can truncate samples and cohort choices can move results between days.

## Verification approach

Compare independent fixture totals across both clock changes, cancellation after requeue, multiple assignments and missing endpoints.

[Design detail](../architecture/reporting-architecture.md) · [Decision index](README.md)
