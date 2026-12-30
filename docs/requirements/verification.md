# Release checks and evidence

**These are future release checks. No verification result is implied.** Each release inherits the prior checks. Record the tested commit, environment, expected and actual outcomes and evidence links before marking a check passed.

## P0 · v0.1.0

- **P0-AC-01** · Q3, Q23, Q26 · Register, sign in and sign out as a customer.
- **P0-AC-02** · Q22–Q25 · A provisioned agent can enter the staff workspace. A customer cannot.
- **P0-AC-03** · Q5, Q42 · Save a valid case and first message together. Failure leaves neither.
- **P0-AC-04** · Q7 · Concurrent creation leaves a single unfinished case.
- **P0-AC-05** · Q6, Q36 · An agent sees a waiting case and opens it on acceptance.
- **P0-AC-06** · Q69 · Concurrent acceptance produces one owner.
- **P0-AC-07** · Q8 · Capacity holds under competing requests across tabs.
- **P0-AC-08** · Q12, Q21 · Two independent clients exchange live messages both ways.
- **P0-AC-09** · Q14 · Resending after a lost acknowledgement leaves one record.
- **P0-AC-10** · Q9, Q74 · Refresh restores the case and durable transcript.
- **P0-AC-11** · Q10 · The customer cancels Waiting. It disappears from the queue.
- **P0-AC-12** · Q10 · Test customer and assigned-agent closure separately.
- **P0-AC-13** · Q11, Q20 · Both terminal states reject new messages, edits and reopening.
- **P0-AC-14** · Q30, Q77 · Reject unrelated users over HTTP and SignalR.
- **P0-AC-15** · Q45–Q50 · Complete the core flow on desktop and mobile.
- **P0-AC-16** · Q81, Q85 · All applicable established CI checks pass.
- **P0-AC-17** · Q90 · Start from a clean clone using the documented local setup.

## P1 · v1.0.0

- **P1-AC-01** · Q24–Q28 · Demonstrate verification, activation, password recovery, renewal and revocation.
- **P1-AC-02** · Q15–Q16 · Match unread counts to persisted messages and actual viewing.
- **P1-AC-03** · Q17, Q74–Q75 · Recover missed events on reconnect and during silent notification loss.
- **P1-AC-04** · Q27 · Synchronise independent devices without sharing logout or multiplying capacity.
- **P1-AC-05** · Q38 · Exercise both sides of the five-minute cutoff and preserve the transcript.
- **P1-AC-06** · Q33 · Disablement immediately ends access and releases active assignments.
- **P1-AC-07** · Q52–Q59 · Reconcile all figures with SQL, including empty samples and Melbourne daylight-saving boundaries.
- **P1-AC-08** · Q34–Q51, Q60–Q64 · Walk through all 26 logical views or equivalent capabilities.
- **P1-AC-09** · Q69 · Pass CON-001 through CON-008.
- **P1-AC-10** · Q83 · Pass E2E-001 through E2E-016.
- **P1-AC-11** · Q68–Q72 · Publish reproducible measurements against every MVP performance threshold.
- **P1-AC-12** · Q82 · Meet every line coverage target and demonstrate critical-rule coverage.
- **P1-AC-13** · Q50, Q84 · Complete manual and automated WCAG 2.2 AA evaluation with no unresolved critical barriers.
- **P1-AC-14** · Q85 · All five required jobs pass on the release candidate.
- **P1-AC-15** · Q86–Q87 · Rebuild the demo from Bicep.
- **P1-AC-16** · Q88 · Validate an actual demo deployment and report measured costs separately from projections.
- **P1-AC-17** · Q76 · Demonstrate isolated backup, recovery and application rollback.
- **P1-AC-18** · Q90 · Trace each delivered requirement to verification evidence.

## Concurrency catalogue

| ID | Exercise | Required outcome |
| --- | --- | --- |
| **CON-001** | 50 eligible agents accept one case | One success, 49 conflicts |
| **CON-002** | One customer issues 20 distinct create requests | One unfinished case |
| **CON-003** | One free agent tries 10 simultaneous accepts | At most three active assignments |
| **CON-004** | Submit one logical message 100 times | One durable message |
| **CON-005** | Race cancellation against acceptance | One valid transition |
| **CON-006** | Both participants close simultaneously | One closure event |
| **CON-007** | Race reconnect and grace expiry | Respect the deadline and retain at most one owner |
| **CON-008** | Disable an agent during acceptance | No active case remains owned by the disabled agent |

## End-to-end catalogue

| ID | Journey | Expected observation |
| --- | --- | --- |
| **E2E-001** | Register, verify and log in | Customer home opens |
| **E2E-002** | Submit first enquiry | Waiting entry and first message appear |
| **E2E-003** | Accept and reply | Customer sees assigned agent and reply |
| **E2E-004** | Exchange live messages | Both transcripts converge without refresh |
| **E2E-005** | Cancel while waiting | Queue removes the case |
| **E2E-006** | Agent closes | Both sides become read-only |
| **E2E-007** | Customer closes | Agent capacity returns |
| **E2E-008** | Refresh | Same case and messages return |
| **E2E-009** | Disconnect, send, reconnect | Missing messages appear once |
| **E2E-010** | Two agents compete | Only the winner receives access |
| **E2E-011** | Agent remains offline five minutes | Requeue once with history |
| **E2E-012** | Disable a working agent | Sessions revoked and work released |
| **E2E-013** | Try unrelated conversation access | No transcript or live updates disclosed |
| **E2E-014** | Compare dashboard to SQL fixtures | Counts, rates and time ranges match |
| **E2E-015** | Complete support on mobile | Navigation, keyboard and actions remain usable |
| **E2E-016** | Read in one of two tabs | Both unread counters converge |

## Performance protocol

- Use a Release build, fixed seed and documented hardware, database and network.
- Warm the service, ramp to target and sustain for 15 minutes.
- Measure cold starts separately.
- Report mean, P50, P95, P99, maximum and error rate.
- Keep unexpected errors below 1% under normal load.
- Report expected business conflicts separately.
- Use isolated load fixtures and separate runs for the 50-agent race and the normal 20-agent load.
