# SignalR and private messaging

`API/Program.cs` maps `/hubs/presence` and `/hubs/message`. Angular root services in `client/src/app/_services` use accessTokenFactory and automatic reconnect. Presence starts on setCurrentUser. `MemberDetailComponent` owns the Messages tab connection. See [access controls](security-assessment.md).

## Verified hub path

```mermaid
sequenceDiagram
    participant UI as Member UI
    participant C as MessageService
    participant H as MessageHub
    participant D as Repositories and SQL
    participant P as PresenceHub clients
    participant G as Pair group clients
    UI->>C: Activate Messages tab
    C->>H: Connect with peer username and bearer
    H->>H: Join ordinal username pair group
    H->>D: Find or create group and save connection
    H-->>G: UpdatedGroup
    H->>D: Load unread rows and project thread
    H->>D: Save read changes if pending
    H-->>C: ReceiveMessageThread
    UI->>C: Submit content and username
    C->>H: Invoke SendMessage
    H->>D: Resolve both users and load group
    alt Recipient connection in stored group
        H->>H: Set DateRead
    else Recipient outside group
        H->>H: Look up local presence connections
        opt Connections available
            H-->>P: NewMessageReceived notification
        end
    end
    H->>D: Add Message and Complete
    opt Save reports changes
        H-->>G: NewMessage DTO
        G-->>UI: Append via thread signal
    end
    C->>H: Disconnect
    H->>D: Remove stored connection and save
    H-->>G: UpdatedGroup
```

- **Routing** — `SignalR/MessageHub.OnConnectedAsync` reads the peer query and caller name claim. It joins the SignalR group before persisting a Connection. UpdatedGroup includes the stored group with usernames and connection IDs (also modelled in `_models/group.ts`). Prefer minimal participant state. Group names concatenate ordinal-sorted names with a hyphen. No membership table binds the caller to an authorised case. SendMessage rejects self by lowercased comparison, resolves both users and computes the destination from resolved names independently of the joined group. No explicit peer existence check on join, consistent canonicalisation or unambiguous identifier scheme.
- **Presence** — authorised `PresenceHub` broadcasts first online and last offline to others and returns the online list to the caller. Singleton `PresenceTracker` holds static per-name lists for tabs/devices. Mutations and online snapshots lock the dictionary. Static GetConnectionsForUser reads outside that lock then locks a different object. Concurrent snapshots are unsafe. Empty lists also pass the hub's non-null count check. Offline recipients rely on later history.
- **Persistence** — `Data/MessageRepository` and scoped IUnitOfWork persist per operation. No durable notification retry. A toast can precede a failed save and a committed message can miss its broadcast. `MessagesController.CreateMessage` saves without either event. Its HTTP thread action omits an explicit save, but `LogUserActivity` can flush the same scoped context after the action. Test both paths.
- **Read status** — any recipient connection in the stored group counts as read. Thread retrieval marks incoming unread rows. UpdatedGroup mutates all unread client entries using local time when the peer appears. No visibility check, device acknowledgement or individual agent receipt. PresenceService links toast clicks to the member tab.
- **Recovery** — `MemberMessagesComponent.sendMessage` resets on resolved invocation. Optional chaining can resolve without a connection. Both stop methods only handle Connected. Initial start errors go to console. Rejoining can refresh history, but no explicit gap reconciliation, deduplication or terminal reconnect UX was found. History sorts only by MessageSent. NewMessage appends while ReceiveMessageThread replaces. Concurrent sends or snapshots can reorder or obscure entries. No exactly-once guarantee.
- **Scale** — hub state spans framework groups, SQL membership and process memory. Disconnect cleanup assumes a stored group and can throw. Startup globally clears connections. No backplane or distributed presence found. Additional instances can disagree on online users, notification targets and read status.

**Suitability** — keep SignalR transport and the history concept. Before multi-agent use, require participant checks on join, send and history, stable conversation IDs, committed events, retry-safe message IDs and cursor-based replay. Exercise concurrent tabs, transfers, failed saves and restarts on one instance before evaluating distributed fan-out.
