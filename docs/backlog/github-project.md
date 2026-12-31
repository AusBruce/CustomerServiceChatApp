# Engineering Delivery workspace

[Customer Service Chat App — Engineering Delivery](https://github.com/users/AusBruce/projects/2) belongs to AusBruce and is linked to CustomerServiceChatApp. Initial inspection found no linked project, milestones or open or closed Issues. The other owner project was unrelated and left untouched.

## Saved views

| View | Layout | Saved filter |
| --- | --- | --- |
| [Product Backlog](https://github.com/users/AusBruce/projects/2/views/1) | Table | All records |
| [P0 Walking Skeleton](https://github.com/users/AusBruce/projects/2/views/2) | Table | `release:P0` |
| [P1 MVP](https://github.com/users/AusBruce/projects/2/views/3) | Table | `release:P1` |
| [Engineering Foundation](https://github.com/users/AusBruce/projects/2/views/4) | Table | `epic:EPIC-01` |
| [Delivery Board](https://github.com/users/AusBruce/projects/2/views/5) | Board | All records |
| [Blocked and Needs Decision](https://github.com/users/AusBruce/projects/2/views/6) | Table | `status:Blocked` |
| [Future Backlog](https://github.com/users/AusBruce/projects/2/views/7) | Table | `release:P2,P3` |

GitHub API reads verified names, layout and stored filter expressions. Single-release views isolate increments. Cross-release Epic containers use **P0 + P1** and remain visible in Product Backlog. No sprint or due-date fields were added.

## Workflow and fields

Move **Backlog → Ready → In Progress → In Review → Done** using the [entry](definition-of-ready.md) and [completion](definition-of-done.md) checks. Use **Blocked** for an explicit impediment, record what will resolve it and reassess before moving back. Native dependency links alone do not move every downstream item to Blocked.

| Field | Interpretation |
| --- | --- |
| Status | Native single selection with the six states above. No work starts by publication. |
| Release | P0, P1, P0 + P1 for mixed parents, P2 or P3. Leave CS-007 unclassified. |
| Epic | Stable EPIC-01 through EPIC-15 for filtering. The native parent Issue owns the hierarchy. |
| Story Points | Numeric, implementation only. Sum child rows once. |
| Work Type | User Story, Technical Enabler, Technical Debt, Testing, Documentation, Infrastructure, Epic, Planning or Discovery. |
| Delivery Priority | Safety for CS-008, Normal for remaining implementation and Deferred for discovery. Containers and planning have no urgency value. |

## Issue conventions

Use the [published mapping](issues.json) for actual Issue URLs. Use native sub-issues and blocked-by links plus the portable body references. Only hard edges block. Use the [dependency notes](dependencies.md) for review gates and recommended order. When a gate is resolved, remove the decision label after recording evidence and update status after reassessment.

Keep release labels `release:P0` through `release:P3` for repository search outside Projects. Use `type:epic` for containers, existing `documentation` for documentation and planning, and `needs-decision` for explicit gates. Use one `area:` label per implementation across admin, auth, backend, database, devops, frontend, quality, realtime, reporting and security. Other classifications and estimates live in Project fields. No existing label was renamed or deleted.

## Safe reconciliation

1. Read all open and closed Issues with pagination, excluding PRs. Match the bracketed stable identifier and check title, repository, state and stored URL. Stop on a collision or unrelated edit.
2. Render the local definitions first. Create only missing parents, then children in dependency order, storing returned URLs after each batch. Restore missing parent and prerequisite links only within this set.
3. Compare Project membership by Issue URL. Fill missing fields using live option IDs. Do not reset subsequent delivery activity from the initial snapshot.
4. Re-read Issues and Project items, including native relationships, and compare against the expected [publication report](publication-report.md). Check rate limits and resume from inventory if interrupted. The repository includes no credential-bearing or automatic publisher.

## Stable documentation and revision policy

Issue bodies use the default branch for repository documents. The revised catalogue validates target paths in the proposed tree. The new backlog documents are pending merge. After PR #109 merges, open the Ready link on [CS-007](https://github.com/AusBruce/CustomerServiceChatApp/issues/21) and the shared Done link on an existing and a new implementation Issue. Confirm both default-branch paths independently using read-only requests.

```sh
gh api 'repos/AusBruce/CustomerServiceChatApp/contents/docs/backlog/definition-of-ready.md?ref=main' --jq .path
gh api 'repos/AusBruce/CustomerServiceChatApp/contents/docs/backlog/definition-of-done.md?ref=main' --jq .path
```

For a revision, compare the current body with the last published definition before applying its replacement. Skip changes already present. Stop on unrelated edits and preserve live metadata. Resolve new Issue URLs from creation responses. Update only changed estimates, fields and direct blockers. The [read-only comparator](reconcile.py) checks all six status options, saved views, membership, labels, Issue links and field values. It never publishes changes.
