# Delivery metrics

Use [Sprint 1 tracking](sprint-01/tracking.md), the Issue history, PR revisions and [review](templates/sprint-review.md). Record only observed events. Count implementation tickets by unique CS identifier. Exclude Epics, planning and discovery. Never use AI token consumption or lines of code as a measure of value.

| Measure | Calculation |
| --- | --- |
| Original commitment | Sum of initial implementation estimates frozen at selection. Sprint 1 starts with 3 + 2 + 2 = 7. |
| Added and removed | Two separate sums of approved scope movements at their recorded estimates. Each movement has one log entry. Preserve the original even after removal or re-entry. |
| Current scope | Original + additions − removals. Reconcile against the unique current list. Do not remove completed work to change the result. |
| Completed points and tickets | Sum whole estimates and count distinct items first satisfying Done with evidence in the period. Record original and added completions separately. No partial points. |
| Remaining | Current scope minus credited completion. Initially 7 + 0 − 0 − 0 = 7 points. |
| Carry-over | Count distinct unfinished tickets still in scope at the boundary. Record a reason and any remaining estimate separately. Keep the original period intact. |
| Blocked | Count distinct current Blocked tickets at the snapshot. Separately record how many encountered a blocker during the period. |
| Independent review defects | Count unique confirmed defects first reported by independent review, with links. Exclude duplicate remarks and optional preferences. |
| Rework | Count each return from In Review to In Progress for correction once. Report alongside defects since one correction can address multiple findings. |
| Cycle time | Actual elapsed time from first In Progress to verified Done, including waits. Record time zone and blocked intervals separately. Missing timestamps mean unavailable. |
| Goal outcome | At review record met, partially met or unmet and cite evidence for each intended outcome. Point totals alone do not decide it. |
| Rolling velocity | After three completed periods, use the mean of whole implementation points completed in the last three comparable Sprints. Show each observation, any exclusions and scope or availability differences. |

If work reopens before the boundary, withdraw its provisional credit until Done again. If prior credit was erroneous, record a dated correction against the original period and reconcile the unique-ID ledger before later credit. A genuinely new defect needs its own scope. Never award the same ticket twice.

Cadence is the planning interval. Actual elapsed work, original scope and verified output are separate observations. Sprint 1 starts with zero completed tickets and no velocity history. Do not backfill a burndown curve or convert points into hours. The three-period window is an initial reporting convention to revisit with evidence.
