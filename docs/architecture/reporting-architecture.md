# Reporting architecture

**P1 · Q51–Q59, Q62, Q66–Q68, Q70–Q72.** Reporting owns read-only EF projections and parameterised SQL Server aggregates. Conversations owns operational detail. No client aggregation of paged rows, per-user query loops or warehouse. Q65 defers downloads to P2, with CSV before other formats. No MVP export route. [ADR-010](../adr/ADR-010-reporting.md) covers time semantics.

## Time and consistency

Persist UTC from P0. Translate selected Melbourne calendar dates in Australia/Melbourne to two independent UTC boundaries, inclusive start and exclusive next local midnight after the final day. Never add 24 hours to a UTC start. Days can span 23 or 25 hours. Use local date labels DD/MM/YYYY. Capture one database AsOfUtc per response. Use a short snapshot transaction for multi-query responses with snapshot isolation enabled and verified during provisioning. Otherwise combine related aggregates in one statement with verified statement snapshot semantics. Never use dirty reads.

Use Today, Yesterday, Last 7 Days (default), Last 30 Days and custom ranges up to 90 local days. Propose including the current day in rolling presets. Refresh applicable range panels together. Clearly label current values and today-only tiles separately. Use UTC range predicates on indexed columns, group by a small table of local date boundaries supplied to SQL, and handle missing days explicitly.

## Metric dictionary

A dagger marks a proposed cohort or presentation convention requiring product confirmation. Definitions without a dagger follow the baseline.

| Measure | Time anchor and eligible sample | Computation |
| --- | --- | --- |
| New cases and daily volume | CreatedAt in local reporting day or range | Count cases once, including later cancellations |
| Category and status distribution † | Creation cohort, current status as of query | Group by category or status, avoid counting one case per assignment |
| Waiting customers and longest waits | Current Waiting at AsOfUtc | Count distinct customers, order elapsed AsOfUtc minus CurrentQueuedAt descending, tie by CaseId |
| Active cases and current load | Current Active and open assignment | Count cases and group by owning AgentId. Verify slot count. |
| Available agents | Current enabled connected agents with Available preference below capacity | Count distinct agents, independent of tab count. Obtain effective connectivity from reconciled presence input at snapshot time. |
| Successful accepts † | Assignment AcceptedAt inside range | Count committed intervals by AgentId, including reacceptance, exclude failed attempts |
| Closures and agent attribution | ClosedAt in range, Closed only | Count once, attribute to the interval ended for closure even when customer closed |
| Average first wait † | CreatedAt cohort with FirstAssignedAt present | Mean elapsed creation to first successful acceptance, unchanged by later queue entries |
| Today and daily mean first response † | CreatedAt cohort with FirstResponseAt present | Mean elapsed from creation to first human agent message, including requeue time. Exclude system posts. |
| Mean conversation duration † | ClosedAt cohort, Closed only | Mean ClosedAt minus CreatedAt, no resolution claim |
| Per-agent first reply delay † | AcceptedAt cohort with FirstReplyAt in that same interval | Mean FirstReplyAt minus AcceptedAt by agent, each interval contributes at most once |
| Cancellation rate | CreatedAt cohort, all cases in denominator | Cancelled members of that cohort divided by cohort size, including cancellation after requeue. Zero denominator displays N/A. |

Show sample sizes with averages, exclude missing endpoints and propose N/A for an empty average. Counts use zero when genuinely empty. A cohort can change as cases receive replies or terminate. Do not silently substitute closure or reply cohorts. Confirm † choices and retention implications before baselining reports. The 90-day terminal retention target can make older results incomplete, especially when a selected range falls outside available data. Identify unavailable periods rather than implying zero or retaining extra data without approval.

## Execution, reconciliation and evidence

- Run separate grouped projections for cases and assignment intervals to avoid multiplicative joins. Use conditional counts, wide elapsed-time arithmetic and decimal division. Parameterise exact ID, customer email, agent, category, status, date and reusable order reference filters. Propose agent filter matches any interval, with current and final owner displayed separately. Confirm date and wait-sort semantics for terminal lists. Page 20 on server with ID tie-breaker.
- Begin with [case and interval indexes](database-design.md). Inspect actual SQL and execution plans under the approved seed. Restrict projections to required aggregates. Never include message content or email in aggregate events. Chart.js is preferred only after compatibility review. Provide accessible tables or text equivalents.
- Use OverviewChanged hints to coalesce immediate live refresh of waiting, active, available and workload. Periodically reconcile authoritative snapshots after missed hints. Refresh daily KPIs every 60 seconds, historical analytics on entry/filter change and allow manual refresh. Discard stale responses by filter generation. Report AsOfUtc. Include the SQL-to-registry sampling gap in consistency tests.
- Verify P1-AC-07, P1-SV-004, P1-SV-005 and E2E-014 with independently calculated fixture results. Cover both Melbourne clock changes, midnight boundaries, empty denominators, multiple accepts, unanswered intervals, post-requeue cancellation, customer closure and system-only transcripts. Compare per-agent sums to total accepts, active slots and final closures. Check overview and 90-day latency against the [quality gates](../releases/release-quality-gates.md).
