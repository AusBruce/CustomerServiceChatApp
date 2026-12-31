# Product-owner walkthrough

[Launch and reset](README.md) · [View map](screen-inventory.md)

## Complete one case

1. Open **P1 Simulation** or **P1 Demo**, choose S01 and **Load scenario**. Tess Green has no unfinished enquiry. Open **New enquiry**, select Store Enquiry and enter “Can I collect my online order in Fitzroy?” Use an optional fictional order reference and submit once.
2. Observe Waiting and the elapsed time. Send another message, return Home and continue. The clock is controlled from the review panel. Note the case ID, normally #4857.
3. Use the panel’s **Agent** shortcut. In **Queue** find Tess. Check the preview before accepting. On acceptance inspect the email and case details. On tablet or mobile use the information button. Reply “Yes, please bring your order number.”
4. Switch back using **Customer**. Open **Continue chat** and read the reply. Return as Agent, select the case and inspect the receipt. Choose **Close chat** and confirm. Repeat with customer closure as a separate run.
5. Select **Admin**. Check Overview, then **Cases**. Search for the numeric ID, open its transcript and inspect assignment history. **Audit logs** should include the access. Check **Analytics** for Today. Return as Customer and start another enquiry using the same reference.
6. Reset, select P0 and repeat the core journey. Verify that admin, history navigation, receipt updates and P1 recovery are absent. A known Closed URL still opens for the final agent.

```mermaid
stateDiagram-v2
    [*] --> Waiting: Enquiry and first message
    Waiting --> Active: Eligible agent accepts
    Waiting --> Cancelled: Customer cancels
    Active --> Waiting: P1 disablement or five minutes offline
    Active --> Closed: Customer or assigned agent closes
    Cancelled --> [*]
    Closed --> [*]
```

## Accounts and management

Choose **Sign in page**. Try the wrong portal and the simulated incorrect password. Register a fictional customer. Compare the neutral acknowledgement for a duplicate. In P1 open local verification before explicit sign-in. To reset a password choose **Forgot password**, request a reset and follow the local action. Profile offers a simulated password change.

As Admin open **Agents**, search, filter, create an agent with a unique `@example.test` address and resend activation. Choose **Open latest pending activation** in the review panel, activate and use the staff login. Return as Admin to edit the name or disable and reactivate. Temporary lockout appears separately. Re-enabling access never restores earlier assignments.

## Scenario catalogue

Each load starts a fresh demonstration. Time steps advance every fixture together. Controls for the next failure arm one operation. A normal role switch leaves the shared data in place.

| ID | Starting point | What to inspect |
| --- | --- | --- |
| S01 | New customer | Follow the full walkthrough. Use Fail next send before submitting to test retained input. |
| S02 | Waiting without online agents | Send while waiting, leave, resume and cancel. |
| S03 | Active chat | Switch roles. Try Incoming message, Miss notification, Reconcile and Reverse notifications. Check drafts between threads. |
| S04 | Three active cases | Attempt acceptance. Close a case and verify capacity returns. |
| S05 | Competing acceptance | Select Accept. Another eligible agent wins and the row disappears. |
| S06 | Failed send | Inspect the retained text. Retry manually. |
| S07 | Lost acknowledgement | Compare the unconfirmed entry before and after Retry. Only one committed post remains. |
| S08 | Missed message | Retry connection through Reconnecting and Restoring. Exhaust retries separately and retry manually. |
| S09 | Four minutes offline | Reconnect now and advance one minute. Compare a separate run that reaches five minutes offline. |
| S10 | Deadline reached | Former access is denied. Switch to Priya Shah, accept the same ID and inspect the transcript. Try customer cancellation before reacceptance on a separate run. |
| S11 | Closed case | Test final-agent access, including direct reload in P0. Earlier assignees cannot browse it. |
| S12 | Cancelled case | Confirm read-only presentation, no closing agent and a fresh enquiry path. |
| S13 | 106-message transcript | Leave older incoming messages unseen. Jump to first unread and scroll through the gap. Change to P0, reopen Chat and use Earlier messages. |
| S14 | Admin on Alex’s details | Disable and confirm. Verify requeue, blocked sign-in, audit entry and no restored assignments on reactivation. |
| S15 | Staff wake after 20 minutes | Inspect renewed ticket, advance 15 minutes without a product action and expect sign-in. Compare absolute limits using clock controls. |
| S16 | Empty custom period | Choose Partial retention, Reporting error and Try again. Compare Today, Yesterday and Last 7 Days. |

## Interaction review after the design approval

1. **R1 · S09, S02 and S03.** Save a draft in S09. Try Close chat at four minutes offline. Reconnect before five minutes and check that the chat remains Active until you explicitly confirm. Repeat after advancing one minute instead. The former agent should lose access. In S02 or S03 choose Disconnect as the customer, then try Cancel or Close. The draft and original state should remain.
2. **R2 · S13.** Jump to first unread and note the first visible message. Trigger Incoming message twice, then Miss notification and Reconcile. The view should stay anchored. Select the new-message count to reach the latest posts. An earlier unseen gap still blocks the read cursor. Repeat near the bottom and check that the view follows automatically.
3. **R3 · S03.** Arm Fail next send, submit up to 2,000 fictional characters, then type a different draft. Inspect the original using View, dismiss with Escape and choose Retry. Repeat with Lose next acknowledgement. Check for a single copy, the retained draft and focus in the composer.

Only Connected permits participant commands. A missed or reordered hint while Connected leaves the simulated command channel available. Disconnected, Reconnecting, Restoring and Failed do not. There is no separate HTTP-only mode. The simulated authority can still requeue or disable an agent during a disconnection. No user action is replayed on reconnection.

## Additional checks

- In P1 select Away, reply to existing work and attempt acceptance. At capacity Busy takes precedence. Use Add connection and Drop one connection, then disconnect the last connection. Process failure uses the previous 15-second observation boundary.
- In Queue, simulate arrivals and removals. Remove all entries to inspect the empty state. Choose an agent without work for an empty Inbox. Use an unmatched search for empty results.
- Select Mia Chen for multi-page customer history. In Admin inspect more than 20 cases. Use fictional long unbroken text, emoji and multilingual content. Never use real customer details.
- Use **Reset demo** before another independent review. No acceptance or production result is implied.
