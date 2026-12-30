# ADR-012 · Incremental Legacy Migration

**Status** — Proposed

**Relevant requirements** — Q23, Q30, Q42, Q74, Q76, Q81, Q82, Q89, Q90

## Context

The repository has existing migration history and generated assets. Pair chat cannot reliably identify historical cases.

**Decision drivers** — Preserve history, unknown data rights, small reviews and repeatable rollback.

## Options considered

Rewrite, bulk in-place conversion or compatibility checkpoints with additive schema and selective replacement.

## Recommended decision

Separate baseline protection, runtime upgrades, schema expansion, feature cutover and retirement. Require owner approval for unknown data.

**Rationale** — Stable checkpoints isolate regressions and avoid fabricating customer roles or case history.

## Consequences

- **Positive** — Earlier verification and bounded rollback units.
- **Negative** — Legacy surfaces coexist temporarily.
- **Risks** — An incompatible old writer or unapproved mapping could corrupt migrated data.

## Verification approach

Rehearse clean and upgraded databases, compare source dispositions, test prior image compatibility and reconcile post-cutover writes.

[Design detail](../architecture/migration-strategy.md) · [Decision index](README.md)
