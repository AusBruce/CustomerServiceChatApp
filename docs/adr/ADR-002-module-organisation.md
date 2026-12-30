# ADR-002 · Solution and Module Organisation

**Status** — Proposed

**Relevant requirements** — Q30, Q81, Q89, Q90

## Context

The API currently mixes controllers, mapping, repositories, hub decisions and Identity in a single project.

**Decision drivers** — Visible ownership, few project references and incremental extraction.

## Options considered

Horizontal layers, module folders in a shared application library, or separate projects for each module.

## Recommended decision

Use Web, Modules and Sql projects. Keep six feature namespaces in Modules with public operations and narrow ports. Test dependency direction.

**Rationale** — This preserves vertical changes without multiplying assemblies. Conversations can coordinate assignments without a reverse dependency.

## Consequences

- **Positive** — One composition root and explicit test seams.
- **Negative** — Namespaces offer weaker isolation than assemblies.
- **Risks** — Shared contracts could accumulate unrelated business logic.

## Verification approach

Reject forbidden assembly and namespace edges, test module operations without HTTP and review public API changes.

[Design detail](../architecture/solution-structure.md) · [Decision index](README.md)
