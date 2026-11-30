# Engagement & Insights — User Stories and Acceptance Criteria

**Module owner:** Ekloan Kalludra (Member C)
**Module:** Abonimet & Agregimi — Engagement & Insights (subscriptions, in-app notifications, dashboard)
**Status:** Day 1 draft — to be frozen together with the MVP scope

---

## 1. Module purpose

Engagement & Insights keeps people informed about reports they care about and gives
ministry staff a summary view of how the system is performing. It does **not** change
report data. It only **observes** events from Reporting and Operations and **reads**
metrics through their provided interfaces.

## 2. Actors

| Actor | What they do in this module |
|---|---|
| Citizen | Subscribes/unsubscribes to reports, reads notifications |
| Ministry staff | Views the dashboard; can also receive notifications for subscribed reports |
| Administrator | Views the dashboard |
| System (event observer) | Creates subscriptions and notifications when events arrive |
| Anonymous visitor | No access to this module |

## 3. User stories

### Subscriptions

**ENG-01 — Automatic subscription for the reporter**
As a citizen, I want to be subscribed automatically to the report I submit, so that I
am informed about its progress without doing anything extra.

- Given a citizen submits a report successfully
  When the `ReportSubmitted` event is handled
  Then an active subscription exists for that citizen and report.
- The citizen receives one notification of type `ReportReceived` with the report's
  reference code.
- If the event is handled twice for the same report, there is still only one subscription.

**ENG-02 — Subscribe to a public report**
As a citizen, I want to follow a public report someone else submitted, so that I know
when a problem in my neighbourhood is fixed.

- Given I am logged in and the report exists and is public
  When I click "Follow"
  Then an active subscription is created and the button changes to "Unfollow".
- Subscribing to a report I already follow returns success and creates no duplicate.
- Subscribing to a rejected/non-existent report returns 404 and creates nothing.
- Anonymous users see the button disabled with a "Log in to follow" hint.

**ENG-03 — Unsubscribe**
As a citizen, I want to stop following a report, so that I no longer receive its updates.

- Given I have an active subscription
  When I click "Unfollow"
  Then the subscription is removed and I receive no further notifications for that report.
- Existing notifications for that report stay in my list.
- Unsubscribing when not subscribed returns success and changes nothing.

**ENG-04 — View my subscriptions**
As a citizen, I want to see which reports I follow, so that I can manage them.

- The list shows reference code, title, current status and date followed.
- Newest first, paginated (20 per page).
- I only see my own subscriptions.

### Notifications

**ENG-05 — Notification on status change**
As a subscriber, I want a notification when a report's status changes, so that I know
what is happening with it.

- Given a report has N active subscribers
  When one successful `ReportStatusChanged` event is handled
  Then exactly N notifications are created — one per subscriber.
- The notification contains the reference code, the new status and the time of the change.
- A staff note is included only if it is marked public (internal work notes are never shown).
- An invalid/rejected transition publishes no event, so no notification is created.
- The staff member who made the change is not notified about their own action.

**ENG-06 — View my notifications**
As a logged-in user, I want to see my notifications, so that I can catch up on updates.

- Newest first, paginated (20 per page).
- Unread notifications are visually different from read ones.
- Clicking a notification opens the related report's details page and marks it as read.
- Empty state: "You have no notifications yet."

**ENG-07 — Unread counter**
As a logged-in user, I want to see how many unread notifications I have, so that I
notice new updates.

- The navigation bar shows a badge with the unread count; hidden when the count is 0.
- Counts above 99 are shown as "99+".
- The count refreshes on page navigation and at least every 60 seconds (polling — no
  real-time/SignalR in the MVP).

**ENG-08 — Mark one notification as read**
As a user, I want to mark a notification as read, so that my unread count is accurate.

- Given the notification belongs to me
  When I mark it as read
  Then `isRead = true` and the unread count decreases by one.
- Marking an already-read notification changes nothing and returns success.

**ENG-09 — Mark all as read**
As a user, I want to mark all my notifications as read at once.

- All my unread notifications become read; the badge disappears.
- Other users' notifications are not affected.

**ENG-10 — Notification privacy**
As a user, I want my notifications to be private.

- Requesting or modifying another user's notification returns 404 (do not reveal that it
  exists) and changes nothing.
- Anonymous requests to any notification endpoint return 401.

### Dashboard

**ENG-11 — Reports by status**
As ministry staff, I want to see how many reports are in each status, so that I can see
the workload.

- Shows a count for each status: Submitted, InReview, Assigned, InProgress, Resolved, Rejected.
- Statuses with zero reports are shown with 0, not hidden.
- Data comes from `IOperationsMetrics`.

**ENG-12 — Reports by category**
As ministry staff, I want to see how many reports exist per category, so that I know
which infrastructure problems are most common.

- Shows each active category with its report count, sorted by count descending.
- Data comes from `IReportCatalog` (Reporting module).

**ENG-13 — Average resolution time**
As ministry staff, I want to see the average time from submission to resolution, so that
I can measure performance.

- Calculated only from reports with status Resolved.
- Shown in days and hours (e.g. "3 d 4 h").
- If no reports are resolved yet, shows "No resolved reports yet" instead of 0.

**ENG-14 — Dashboard access**
As an administrator, I want only staff and admins to see the dashboard.

- Staff and Administrator roles get 200.
- Citizen gets 403; anonymous gets 401.
- The dashboard link is hidden from citizens in the UI.
- Dashboard loads within 2 seconds against the large seeded dataset (quality scenario C1).

## 4. Business rules

| ID | Rule |
|---|---|
| BR-E1 | At most one active subscription per (user, report). |
| BR-E2 | One successful status change → exactly one notification per active subscriber. |
| BR-E3 | Notifications are only ever created by event observers, never directly by the UI. |
| BR-E4 | A user can only read or modify their own notifications and subscriptions. |
| BR-E5 | Engagement never changes report status or report data. |
| BR-E6 | Internal work notes never appear in notifications. |

## 5. Externally visible states

- **Subscription:** `Unsubscribed` → `Subscribed` → `Unsubscribed`
- **Notification:** `Unread` → `Read` (one-way)

## 6. What this module needs from other modules

Agree on these with Andre (Reporting) and Shend (Operations) on Day 1–2 so nobody is blocked in Week 2.

**Events consumed (Observer pattern):**

```csharp
// published by Reporting (Andre)
public record ReportSubmitted(
    Guid ReportId, string ReferenceCode, Guid CitizenId,
    Guid CategoryId, DateTime SubmittedAt);

// published by Operations (Shend)
public record ReportStatusChanged(
    Guid ReportId, string ReferenceCode,
    ReportStatus FromStatus, ReportStatus ToStatus,
    Guid ChangedByUserId, DateTime ChangedAt, string? PublicNote);
```

**Required interfaces:**

```csharp
// provided by Operations (Shend)
public interface IOperationsMetrics
{
    Task<IReadOnlyDictionary<ReportStatus, int>> GetCountsByStatusAsync(CancellationToken ct);
    Task<TimeSpan?> GetAverageResolutionTimeAsync(CancellationToken ct);
}

// provided by Reporting (Andre)
public interface IReportCatalog
{
    Task<bool> IsPublicAsync(Guid reportId, CancellationToken ct);
    Task<IReadOnlyList<CategoryCount>> GetCountsByCategoryAsync(CancellationToken ct);
}
```

## 7. Planned endpoints (Minimal API — no controllers)

| Method | Route | Story | Role |
|---|---|---|---|
| POST | `/api/reports/{id}/subscription` | ENG-02 | Authenticated |
| DELETE | `/api/reports/{id}/subscription` | ENG-03 | Authenticated |
| GET | `/api/subscriptions?page=` | ENG-04 | Authenticated |
| GET | `/api/notifications?page=` | ENG-06 | Authenticated |
| GET | `/api/notifications/unread-count` | ENG-07 | Authenticated |
| PATCH | `/api/notifications/{id}/read` | ENG-08 | Authenticated (owner) |
| PATCH | `/api/notifications/read-all` | ENG-09 | Authenticated |
| GET | `/api/dashboard` | ENG-11–13 | Staff, Admin |

## 8. Out of scope (MVP)

Email/SMS delivery, push notifications, real-time SignalR, notification preferences per
type, exporting dashboard data, date-range filters, charts beyond simple bar/number tiles.

## 9. Traceability (starter)

| Story | Conceptual classes | Quality scenario |
|---|---|---|
| ENG-01–04 | Subscription, User, Report | — |
| ENG-05 | Notification, Subscription, StatusChange | C2 (exactly one notification per subscriber) |
| ENG-06–10 | Notification, User | B2-style security (owner-only access) |
| ENG-11–14 | Report, Category, StatusChange | C1 (dashboard ≤ 2 s) |
