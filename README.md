# PerQytetin

**Një Platformë Raportimi të problemeve lidhur me Infrastrukturën Urbane në Kosovë**

PerQytetin është një aplikacion "full-stack", i projektuar për të ndihmuar qytetarët të raportojnë problemet e infrastrukturës urbane dhe për t'i mundësuar stafit të ministrisë së infrastrukturës që t'i shqyrtojnë, ndjek dhe t'i zgjidh ato.

Platforma synon të përmirësojë komunikimin midis qytetarëve dhe ministrisë së infrastrukturës duke ofruar një sistem të centralizuar për raportimin e problemeve të infrastrukturës, monitorimin e progresit të tyre dhe aksesin në informacionin përkatës.

## Vështrimi i përgjithshëm i projektit

Qytetarët mund të raportojnë probleme të tilla si ndricimi i dëmtuar i rrugëve, dëmtimi i rrugëve dhe probleme të tjera të infrastrukturës urbane. Stafi mund të shqyrtojë raportet hyrëse, t'ua caktojë ato departamenteve përkatëse dhe të menaxhojë zgjidhjen e tyre.

Platforma gjithashtu ofron njoftime për qytetarët e interesuar dhe një panel kontrolli që ofron një pasqyrë të përgjithshme të problemeve të raportuara dhe progresit të zgjidhjes së tyre.

### Rrjedha e përgjithshme

1. Një qytetar poston një problem me infrastrukturën.
2. Stafi shqyrton raportin e paraqitur.
3. Raporti i caktohet departamentit dhe anëtarit përkatës.
4. Stafi punon mbi cështjen e raportuar dhe përditëson statusin e saj.
5. Qytetarët marrin njoftime në lidhje me ndryshimet e statusit.
6. Menaxhmenti mund të monitorojë raportet dhe statistikat e zgjidhjes përmes një paneli kontrolli.

## Vecoritë (Features)

### Vecoritë e Qytetarit

- Regjistrim dhe autentikim
- Dorëzon raportet e infrastrukturës me përshkrime, kategori, vendndodhje dhe fotografi.
- Shfleton publikimet tjera.
- Filtro publikime në bazë të kategorisë dhe statusit.
- Abonim për raportet dhe merr njoftime brenda aplikacionit.

### Vecoritë e stafit të ministrisë së infrastruktures

- Qasje në një list të raporteve komunale.
- Rishikimi dhe refuzimi i raportet e paraqitura.
- Cakton qështje në departamentet adekuate
- Përditëson statuset e raporteve përmes tranzicioneve të kontrolluara.
- Shiko historinë e problemeve.
- Shton shënime të brendshme të punës.

### Paneli (Dashboard)

- Shfaq raportet e grupuara sipas statusit.
- Shfaq raportet e grupuara sipas kategorisë.
- Monitoron kohën mesatare të zgjidhjes së raporteve.

## Jeta e Publikimeve

Raportet (Publikimet) ndjekin një cikël jetësor të kontrolluar:

`Submitted → InRevieë → Assigned → InProgress → Resolved`

Publikimet mund të refuzohen edhe gjatë fazave fillestare të shqyrtimit.

cdo tranzicion i suksesshëm i statusit regjistrohet në historikun e publikimit. Përdoruesit e abonuar marrin një njoftim brenda aplikacionit kur ndryshon statusi i një publikimi.

## Arkitektura

PerQytetin ndjek një arkitekturë **Layered Modular Monolith**.

Aplikacioni është i ndarë në tre (3) module funksionale.

### Shtresat e Arkitekturës

- **Presentation Layer:** React 'frontend' dhe ASP.NET Core API endpoints.
- **Business Layer:** Application facades, domain services, business rules, and event handling (ide skam qysh me përshkru qëto anglisht).
- **Data Layer:** Entity Frameëork Core dhe aksesi në bazën e të dhënave.

Rrjedha e punës ështe:

`Presentation → Business → Data`

**MVC (Model-Vieë-Controller) nuk është përdorur.**

### Paternat e Dizajnit

Arkitektura përshfinë paternat e dizajnit:

- **Facade:** Ofron pika hyrjeje të thjeshtuara në secilin modul funksional.
- **Observer:** Lejon që trajtuesit e njoftimeve të reagojnë ndaj ngjarjeve të domenit pa e lidhur ngushtë modulin e Angazhimit me modulet e Raportimit dhe Operacioneve.

## Modulet funksionale (të shënuara anglisht)

| Module                | Përgjegjësitë                                                                                                                    | Përgjegjës      |
| --------------------- | -------------------------------------------------------------------------------------------------------------------------------- | --------------- |
| Raportimi & Publikimi | Dorëzimi i raporteve, menaxhimi i kategorive, raportet publike, kërkimi, dhe detajet e raporteve.                                | Andre Rasi      |
| Shqyrtimi & Zgjidhja  | Rishikimi i raportit, refuzimi, caktimi, tranzicionet e statusit, historiku i statusit, shënimet e punës dhe metrikat operative. | Shend Tytynxhiu |
| Abonimet & Agregimi   | Abonimet, gjenerimi i notifikimeve, agregimi i panelit (dashboard-it)                                                            | Ekloan Kalludra |

### Përgjegjësitë e ekipës

cdo anëtar është përgjegjës për modulin e tij në të gjitha shtresat e prezantimit, biznesit dhe të dhënave.

| Emri            | Moduli                | Përgjegjësi tjera |
| --------------- | --------------------- | ----------------- |
| Andre Rasi      | Raportimi & Publikimi | ...               |
| Shend Tytynxhiu | Shqyrtimi & Zgjidhja  | ...               |
| Ekloan Kalludra | Abonimet & Agregimi   | **Paketat:** `Presentation/Engagement`, `Business/Engagement`, `Business/Engagement/Handlers`, `Data/Engagement`, `Business/Shared/Events`<br>**Klasat:** `SubscriptionEndpoints`, `NotificationEndpoints`, `DashboardEndpoints`, `EngagementFacade`, `SubscriptionService`, `NotificationService`, `DashboardService`, `ReportSubmittedHandler`, `ReportStatusChangedHandler`, `DomainEventDispatcher`, `Subscription`, `Notification`<br>**Tjera:** CI (GitHub Actions), Vite proxy |

Autentikimi, struktura e bazës të dhënave, etj, janë përgjegjësi të cdo anëtari.

## Teknologjitë e Përdorura (Tech Stack)

### Backend

- ASP.NET Core ëeb API
- ASP.NET Core Minimal APIs
- C#
- Entity Frameëork Core
- Npgsql
- PostgreSQL
- ASP.NET Core Identity
- xUnit
- Sëagger / OpenAPI

### Frontend

- React
- JavaScript
- Vite
- React Router
- React Hook Form

### Tjera

- Git and GitHub
- GitHub Actions
- PlantUML / draë.io

## Struktura e 'Repository'

```text
PerQytetin/
├── docs/
│
├── backend/
│   ├── PerQytetin.Api/
│   │   ├── Presentation/
│   │   │   ├── Reporting/
│   │   │   ├── Operations/
│   │   │   ├── Engagement/
│   │   │   └── Shared/
│   │   ├── Business/
│   │   │   ├── Reporting/
│   │   │   ├── Operations/
│   │   │   ├── Engagement/
│   │   │   └── Shared/
│   │   └── Data/
│   │       ├── Reporting/
│   │       ├── Operations/
│   │       ├── Engagement/
│   │       └── Shared/
│   │
│   └── PerQytetin.Tests/
│       ├── Reporting/
│       ├── Operations/
│       └── Engagement/
│
├── frontend/
│   └── src/
│       ├── modules/
│       │   ├── reporting/
│       │   ├── operations/
│       │   └── engagement/
│       └── shared/
│
├── .gitignore
└── README.md
```

## Fushëveprimi i projektit

Publikimi fillestar përqendrohet në rrjedhën thelbësore të punës për raportim dhe zgjidhjen e problemeve nga qytetari në bashki.

Më poshtë janë jashtë fushëveprimit të MVP-së aktuale (duke marrë parasysh kohën e limituar):

- Notifikimet përmes Email and SMS.
- 'Real-time' notifikime.
- Komentet, diskutimet.
- Zbulimi i publikimeve të dyfishta bazuar në inteligjencën artificiale
- Kubernetes dhe microservices.
- Integrim real.

## Parakushtet

- .NET SDK 10
- Node.js dhe npm
- PostgreSQL
- Git

## Kontribuesit

Developed by:

- Shend Tytynxhiu | ID: 242573278
- Andre Rasi | ID: 242573800
- Ekloan Kalludra | ID: 242573584
