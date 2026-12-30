# CS-001 · Existing application audit

**30 December 2026** · [Baseline ee0eb7c](https://github.com/AusBruce/CustomerServiceChatApp/tree/ee0eb7c2b0dc443bf4d06554291f5e4d742f3085) · Documentation only

The application supports private member chat. Its central constraint is that a pair of usernames defines a thread, its routing and much of its read state. A service case must survive changes in staffing. Preserve working contracts while introducing a separate conversation identity in a later phase.

**Decision requested** — approve a safety and verification ticket after independent review. Defer feature migration and production use. Review the deployment trigger before merging any documentation into main.

| Review question | Evidence |
|---|---|
| What exists and how does it fit together? | [Current state and system diagram](current-state-assessment.md) |
| What compiled or ran? | [Baseline verification](baseline-verification.md) |
| Where does business logic live? | [Backend](backend-assessment.md) and [frontend with dependency diagram](frontend-assessment.md) |
| What data survives a disconnect? | [Database and ER diagram](database-assessment.md) and [SignalR sequence](signalr-assessment.md) |
| How is access controlled? | [Defensive review and login sequence](security-assessment.md) |
| What protects changes? | [Engineering and test plan](engineering-assessment.md) |
| What should survive the transition? | [Feature reuse matrix](feature-reuse-matrix.md) |
| Which risks matter first? | [Debt register](technical-debt-register.md) and [strategy and priorities](modernisation-recommendations.md) |

**Reading convention** — verified means visible in tracked source or explicitly observed in a command. Partial means part of the workflow exists. Missing means no implementation found in the baseline. Runtime effects remain unverified unless reported in the command record. Proposed changes are future work. Paths start at repository root, with API and client subdirectories abbreviated within their sections.
