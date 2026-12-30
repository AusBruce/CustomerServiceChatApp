# ADR-011 · Azure Hosting and Deployment

**Status** — Proposed

**Relevant requirements** — Q73, Q76, Q79, Q80, Q85, Q86, Q87, Q88

## Context

The disabled legacy workflow targets Azure App Service after a main push. The approved demo uses Container Apps and Azure SQL.

**Decision drivers** — Reproducibility, approval control, recovery and measured cost.

## Options considered

Legacy automatic deployment, manually promoted single-replica image or scaled services.

## Recommended decision

Use the approved Australia East destination and Bicep. Recommend immutable images, isolated migration identity, manual promotion and exclusive serving revision.

**Rationale** — Single-instance self-hosted SignalR matches the demo. Scale-to-zero requires independent deadline recovery.

## Consequences

- **Positive** — A reviewable deployment unit with explicit rollback.
- **Negative** — Maintenance windows and cold starts are possible.
- **Risks** — Revision overlap, lost keys and telemetry spend could invalidate the demo.

## Verification approach

Rebuild from Bicep, test WebSockets and restart, restore a separate database, roll back and reconcile actual billing.

[Design detail](../architecture/observability-deployment.md) · [Decision index](README.md)
