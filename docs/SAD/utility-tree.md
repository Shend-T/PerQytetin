# PerQytetin – Utility Tree (Abonimet & Agregimi)

Skenarët e cilësisë për modulin Abonimet & Agregimi (Ekloan Kalludra). Vlerësimi bëhet sipas
**Rëndësisë** dhe **Vështirësisë** (H / M / L).

## 1. Pema

![Utility Tree – Abonimet & Agregimi](../diagrams/utility_tree.png)

Burimi: faqja "6 Utility Tree (C1, C2)" në `docs/diagrams/Diagramet_Abonimet_Ekloan.drawio`.

## 2. Skenarët

| ID | Atributi | Skenari | Rëndësia / Vështirësia |
|---|---|---|---|
| C1 | Performanca | Me 10.000 raporte dhe historik të madh statusesh, paneli kthen të gjitha agregimet brenda 2 sekondave. | M / M |
| C2 | Besueshmëria | Një ndryshim i suksesshëm statusi krijon saktësisht një njoftim për çdo abonent aktiv; asnjë dyfishim dhe asnjë njoftim për tranzicion të refuzuar. | H / M |

## 3. Skenari i detajuar: C2 – Besueshmëria e njoftimeve

| Elementi | Përshkrimi |
|---|---|
| Burimi (Source) | Anëtari i stafit. |
| Stimuli (Stimulus) | Ndryshon statusin e një raporti nga `Assigned` në `InProgress`. |
| Mjedisi (Environment) | Funksionim normal; raporti ka 3 abonentë aktivë, njëri prej të cilëve është vetë anëtari i stafit. |
| Artefakti (Artifact) | `ReportStatusChangedHandler`, `NotificationService` dhe tabela `notifications`. |
| Përgjigja (Response) | Krijohet njoftimi `StatusChanged` për 2 abonentët e tjerë, brenda të njëjtit transaksion me ndryshimin e statusit. Autori nuk njoftohet. |
| Matja e përgjigjes (Response measure) | Saktësisht 2 njoftime të reja (0 dyfishime) në 100% të testeve; për një tranzicion të refuzuar krijohen 0 njoftime. |

## 4. Si verifikohen

| Skenari | Verifikimi |
|---|---|
| C1 | Seed me 10.000 raporte; matet koha e `GET /api/dashboard` (≤ 2 s). |
| C2 | `NotificationServiceTests`: `NotifySubscribers_CreatesExactlyOnePerSubscriber_ExceptAuthor`, `NotifySubscribers_DoesNotSave_PublisherSaves`, `Dispatcher_ReportStatusChanged_ReachesHandler_AndCreatesNotifications`. |
