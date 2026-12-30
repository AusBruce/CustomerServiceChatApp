# Frontend assessment

Paths below are under `client/src/app` unless stated. This is a static review supplemented by the [build and spec results](baseline-verification.md). No interactive browser session was run.

## Composition and dependencies

`../main.ts` calls bootstrapApplication with standalone AppComponent. `app.config.ts` provides routing, animations, toast, HTTP interceptors and imported spinner, timeago and modal NgModule providers. Components also import forms, tabs and gallery modules. No application AppModule or lazy route boundaries found.

```mermaid
flowchart TD
    Routes[AppComponent and eager routes] --> Views[Members, messages and admin]
    Views --> Accounts[AccountService]
    Accounts --> Likes[LikesService]
    Accounts --> Presence[PresenceService]
    Views --> Chat[MessageService]
    Views --> Data[MembersService and AdminService]
    Data --> Http[HttpClient and interceptors]
    Likes --> Http
    Accounts --> Http
    Chat --> Http
    Chat --> MH[MessageHub]
    Presence --> PH[PresenceHub]
    Http --> Controllers[API controllers]
    Controllers --> Identity[UserManager and TokenService]
    Controllers --> Media[PhotoService]
    Controllers --> UOW[UnitOfWork]
    MH --> UOW
    MH --> Tracker[PresenceTracker]
    PH --> Tracker
    UOW --> Repos[User, likes and message repositories]
    Repos --> DB[DataContext]
    Identity --> DB
```

- `app.routes.ts` eagerly imports home, errors and guarded children. Member detail uses a resolver, edit has a dirty-form guard and admin adds adminGuard. Unknown paths show home. Messages link back into member profiles. Isolate the conversation route before retiring discovery.
- `_intercepotors/` registers error, JWT and loading handlers. A second provideHttpClient call complicates reasoning about registration. Test the chain before simplifying. Errors flatten model errors, toast on 401 and route on 404/500. Busy handling uses finalize and a development delay. `../environments` uses relative production API/hub paths and local HTTPS on 5001 in development.
- Root services use inject, HTTP observables and writable signals for user, pages, online users, likes and thread. AccountService computes roles. No central store found. Keep signals for rendered state and RxJS for cancellable requests and event lifetimes.

## Specific maintenance risks

| Evidence | Observation and verification target |
|---|---|
| `members/member-detail/member-detail.component.ts` (104 lines) | Coordinates three route subscriptions, gallery, query tab and connection lifecycle. Images append without clearing. Destruction stops the hub but has no explicit route unsubscribe. Check reused routes, late events and teardown before inferring leaks. |
| `members/photo-editor/photo-editor.component.ts` (101 lines) | Required input and memberChange output bridge parent state. MemberEditComponent uses NgForm, a dirty guard and beforeunload. Shallow copies share photo objects. Upload and selection duplicate main-photo logic and call setCurrentUser, restarting presence and likes. Separate session startup from profile updates. |
| `_services/members.service.ts` | Snapshots current user, caches by joined query values and reads current parameters again on response. Invalidation after edits is commented out. Check rapid filter changes, account switching and stale detail data. |
| `messages/messages.component.ts`, `_services/message.service.ts` | Deletion splices the existing page and group updates mutate the existing thread. Returning identical references can miss signal notifications. Thread state survives stop. Test deletion totals, replacement and user changes. |
| `register/register.component.ts` (90 lines), `_forms`, `_validators` | Reactive form, password confirmation subscription, shared date/text inputs and UTC date slicing. Check date boundaries and validation parity. Chat uses NgForm and required input. Prefer explicit teardown for subscriptions spanning views. |
| `admin/user-management`, `_directives/has-role.directive.ts` | Modal hide subscription updates roles. Directive checks roles on init. Test repeated modal use and stale role displays after changes. |
| `members/member-list`, `member-card`, `member-messages` | Fixed col-2 cards, icon-only actions without accessible names, placeholder-only composer and scroll-to-bottom on every view check. Sender images have alt text. Verify keyboard focus, screen reader announcements, zoom, contrast and small screens. |

`client/angular.json` loads Bootstrap plus a full Bootswatch theme, Font Awesome and component library styles. Measure duplication before pruning. Retain pagination helpers, confirmation dialog, busy/error patterns and appropriate form controls after testing. Replace gender defaults in `_models/userParams.ts`, age search and the gallery-centric chat shell.
