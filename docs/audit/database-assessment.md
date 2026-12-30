# Database assessment

`API/Data/DataContext.cs` extends integer-key IdentityDbContext. `Migrations/20250224073927_SqlInitial.cs` and `DataContextModelSnapshot.cs` describe the SQL Server model below. This represents tracked schema intent. No database was inspected.

```mermaid
erDiagram
    AspNetUsers ||--o{ AspNetUserRoles : holds
    AspNetRoles ||--o{ AspNetUserRoles : grants
    AspNetUsers ||--o{ AspNetUserClaims : has
    AspNetRoles ||--o{ AspNetRoleClaims : has
    AspNetUsers ||--o{ AspNetUserLogins : uses
    AspNetUsers ||--o{ AspNetUserTokens : owns
    AspNetUsers ||--o{ Photos : owns
    AspNetUsers ||--o{ Likes : initiates
    AspNetUsers ||--o{ Likes : receives
    AspNetUsers ||--o{ Messages : sends
    AspNetUsers ||--o{ Messages : receives
    Groups |o--o{ Connections : contains
    AspNetUsers {
        int Id PK
        string NormalizedUserName UK
    }
    AspNetRoles {
        int Id PK
        string NormalizedName UK
    }
    AspNetUserRoles {
        int UserId PK,FK
        int RoleId PK,FK
    }
    AspNetUserClaims {
        int Id PK
        int UserId FK
    }
    AspNetRoleClaims {
        int Id PK
        int RoleId FK
    }
    AspNetUserLogins {
        string LoginProvider PK
        string ProviderKey PK
        int UserId FK
    }
    AspNetUserTokens {
        int UserId PK,FK
        string LoginProvider PK
        string Name PK
    }
    Photos {
        int Id PK
        int AppUserId FK
        bool IsMain
    }
    Likes {
        int SourceUserId PK,FK
        int TargetUserId PK,FK
    }
    Messages {
        int Id PK
        int SenderId FK
        int RecipientId FK
        datetime MessageSent
        datetime DateRead
    }
    Groups {
        string Name PK
    }
    Connections {
        string ConnectionId PK
        string GroupName FK
        string Username
    }
```

## Integrity and access

- Selected columns shown. Normalised username and role indexes are filtered unique, normalised email is indexed without uniqueness. Identity dependents and photos cascade. Likes use a directed composite key, no action on source deletion and cascade on target. AppUser navigations distinguish liked/liked-by and sent/received. Both message FKs restrict user deletion. GroupName is nullable without a cascade. Connection username has no user FK.
- `Entities/Message.cs` also stores participant names, content and two deletion flags. `MessagesController.DeleteMessage` hides for each side and removes after both. Renames may split username queries from ID relationships. No unique main photo per user or application row-version check found. Identity stamps are concurrency tokens. Race-test photo selection, simultaneous group creation, likes and two-sided deletes.
- `Data/Seed.cs` skips when any user exists. Otherwise it reads `UserSeedData.json`, creates roles and users through Identity and assigns roles. Individual Identity results are not checked. Partial seed can block a retry. See [startup boundaries](backend-assessment.md).
- `UserRepository` includes photos on tracked username lookups, even when sending. `MessageRepository` includes connections for group changes. Read DTOs use ProjectTo and scalar selections. No explicit AsNoTracking or lazy-loading setup found. No clear per-row lazy N+1 established. Measure generated SQL for photo projections and role lists. `LikesRepository` materialises IDs separately for mutual likes.
- `Helpers/PagedList.cs` counts then skips/takes. `PaginationParams` defaults to page 1 and size 10, caps at 50 without a positive lower bound. Likes have no explicit order and timestamp sorts lack a tie-breaker. `Extensions/HttpExtensions.cs` exposes the Pagination header.
- Thread reads filter on names, synchronously load tracked unread rows then project the entire thread before saving. A returned DTO can lag the saved read state. Migration indexes include sender and recipient IDs separately, target likes, photo owner and connection group. No composite thread/time index. Measure plans before indexing. Bound history with a stable cursor.

## Future data decisions

Retain Identity IDs and evaluate separate customer and agent profiles with scoped roles. Introduce durable conversations, participants, status history, queue and assignment intervals with concurrency protection. Preserve legacy Message IDs and timestamps through a reconciled mapping. A username pair cannot determine case boundaries without a business rule. Keep transient Groups separate. Model per-participant receipts, authorised message attachments with scanning and retention, and auditable access, transfer and deletion events. Photo ownership alone cannot express attachment permissions. Decide archival and deletion rules before retiring likes or demographic fields.
