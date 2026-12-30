# Future backlog

The [release boundaries](../requirements/README.md) and [decisions](../requirements/decisions.md) control classification. “Boundary” means the relevant CS-002 release description supplies the source. Named technologies or variants without a specific decision are examples for assessment only. No vendor, implementation, sprint or release date is approved here.

## P2 · v1.1.0+ · Product Enhancements

**Objective and users** — improve customer access, agent efficiency and administrative control after the portfolio MVP. Entry requires a selected capability, clear value, affected contracts and a scoped story. Exit requires feature evidence, retained applicable checks, compatibility or versioning and independent rollback. Privacy, identity and workflow regressions are risks. Keep advanced routing, platform integrations and AI outside this category.

| Area and capability | Category | Source | Business value | Dependency | Reason deferred |
| --- | --- | --- | --- | --- | --- |
| Access · guest chat | P2 | Q3 | Lower entry friction | Guest ownership rules | MVP requires registration |
| Access · embedded widget | P2 | Q2 | In-storefront help | Host integration | Independent portal first |
| Access · social login | P2 | Boundary | Easier sign-in | Account linking | Email identity suffices |
| Access · MFA | P2 | Q29, Q77 | Protect staff access | Identity and recovery | Demo only until production controls are reviewed |
| Messaging · images and attachments | P2 | Q12 | Share evidence | Authorised media handling | Storage and safety risks |
| Messaging · device-confirmed Delivered | P2 | Q13 | Distinguish device arrival | Device acknowledgement | Sent and Read cover MVP |
| Messaging · typing indicators | P2 | Q19 | Show reply activity | Live sessions | No effect on durable exchange |
| Messaging · offline queue | P2 | Boundary | Queue sends during loss of connectivity | Retry identity | Manual retry first. Server intake with no agent stays P0. |
| Workflow · quick replies and templates | P2 | Q40 | Consistent responses | Approved content | Free text suffices |
| Workflow · internal notes | P2 | Boundary | Share staff context | Staff visibility rules | Additional disclosure risk |
| Workflow · manual transfers and admin unassignment | P2 | Q61 | Redistribute work | Assignment and access history | MVP limits automatic requeue to two triggers |
| Workflow · configurable capacity | P2 | Q8 | Adapt workload | Capacity enforcement | MVP fixes three slots |
| Insight · personal performance | P2 | Boundary | Individual feedback | Agent metrics and privacy | Admin measures first |
| Insight · satisfaction surveys | P2 | Boundary | Collect service feedback | Terminal cases | Separate feedback lifecycle |
| Insight · report downloads | P2 | Q65 | Offline analysis | Authorised reports | In-app reports first, CSV before other formats |
| Communication · transcripts | P2 | Boundary | Additional transcript services | Access and retention | Existing read-only history remains in MVP |
| Communication · email notifications | P2 | Boundary | Reach absent users | Mail delivery and preferences | Account mail is already P1 |
| Operations · user and department administration | P2 | Boundary | Organise staff | Role model | P1 covers agent management only |
| Operations · SLA settings | P2 | Boundary | Configure service expectations | Reliable timing data | No local SLA |
| Experience · themes including possible dark mode | P2 | Boundary | User preference | Accessible colours | Light theme first |
| Experience · internationalisation and localisation | P2 | Boundary | Support more locales | Translation and date rules | Australian English first |
| Experience · PWA | P2 | Boundary | Installable access | Browser support | Responsive web first |
| Delivery · further automation | P2 | Boundary | Reduce manual effort | Reproducible deployment | Controlled promotion first |

**Production exception** — staff MFA is mandatory before real production access, regardless of P2 scheduling. Customer MFA remains optional. This exception does not authorise real customer data in either demo.

## P3 · v2.0.0+ · Advanced Platform

**Objective and users** — reassess automation, connected service and higher scale for customers, agents and operators. Entry requires evidence of value, scale and cost. Require fresh design and acceptance criteria before committing to each item. For exit, review evidence against those criteria and retained contracts. External disclosure, unreliable dependencies and operating cost remain risks. No production launch or automatic adoption follows from this plan.

| Area and capability | Category | Source | Business value | Dependency | Reason deferred |
| --- | --- | --- | --- | --- | --- |
| AI · customer support | P3 | Q4 | Automate suitable enquiries | Safety evaluation | Human-led MVP |
| AI · agent assistance or Copilot | P3 | Q4 | Help draft replies | Staff review and data controls | Quality needs evidence |
| AI · knowledge retrieval including possible RAG | P3 | Boundary | Ground responses in approved material | Curated content rights | Retrieval quality unproven |
| AI · possible tool calling | P3 | AI and integration boundary | Assist connected workflows | Action permissions | Requires fresh risk assessment |
| AI · human handover | P3 | Q4 | Escalate from automation | AI workflow and assignment context | Human service already primary |
| Commerce · order integration, potentially Shopify | P3 | Boundary, Q5 | Retrieve order context | Authorised order contracts | Free-text references suffice |
| Operations · ERP | P3 | Boundary | Connect business records | ERP access and mapping | External dependency |
| Operations · warehouse or WMS | P3 | Boundary | Check fulfilment | Inventory contracts | Data quality and cost |
| Operations · CRM | P3 | Boundary | Connect customer context | Identity matching | Privacy review needed |
| Operations · courier tracking | P3 | Boundary | Resolve delivery queries | Carrier contracts | External availability |
| Transport · managed SignalR | P3 | Boundary, Q87 | Offload connection management | Load and cost evidence | Self-hosted demo first |
| Transport · distributed presence | P3 | Boundary | Coordinate multiple hosts | Cross-host session policy | Single replica first |
| Hosting · horizontal scaling | P3 | Boundary, Q87 | Handle higher demand | Capacity measurements | No measured scale need yet |
| Delivery · transactional outbox | P3 | Q74 | Recover event publication | Transaction boundaries | Assess after reconciliation |
| Delivery · broker, potentially Service Bus | P3 | Q74 | Decouple event delivery | Event contracts | Operating complexity |
| Routing · rotation, least-busy or skills | P3 | Q6 | Improve allocation | Workload and skill evidence | Manual selection first |
| Analytics · data warehouse | P3 | Q66 | Support deeper analysis | Governed reporting data | SQL Server first |
| Clients · native Ionic | P3 | Q45 | Device-specific capabilities | Platform demand | Responsive web first |
| Business · multi-tenancy | P3 | Boundary, Q1 | Serve multiple retailers | Tenant isolation | Single retailer scope |
| Operations · production availability and recovery | P3 | Q73, Q76 | Establish service continuity | Authorised operating model and drills | On-demand demo has separate conditions |

Submit new ideas through [scope governance](README.md). Placement records a candidate only. CS-006 owns detailed refinement.
