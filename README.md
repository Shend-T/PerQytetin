# PerQytetin

**Platformë për raportimin e problemeve të infrastrukturës urbane në Kosovë**

PerQytetin është një aplikacion "full-stack" që u mundëson qytetarëve të raportojnë problemet e infrastrukturës urbane dhe stafit komunal t'i shqyrtojë, t'i caktojë, t'i ndjekë dhe t'i zgjidhë ato.

Platforma synon të përmirësojë komunikimin mes qytetarëve dhe komunës, duke ofruar një vend të vetëm për raportimin e problemeve, ndjekjen e progresit dhe statistikat e zgjidhjes.

## Vështrimi i përgjithshëm

Qytetarët mund të raportojnë probleme si ndriçimi i dëmtuar, rrugët e dëmtuara ose probleme të tjera të infrastrukturës. Stafi komunal shqyrton raportet hyrëse, ua cakton departamenteve dhe punonjësve përkatës dhe menaxhon zgjidhjen e tyre.

Qytetarët e abonuar marrin njoftime brenda aplikacionit, ndërsa paneli (dashboard) jep një pasqyrë të raporteve dhe të progresit të zgjidhjes.

### Rrjedha e përgjithshme

1. Qytetari dorëzon një raport për një problem të infrastrukturës.
2. Stafi e merr raportin nga radha e shqyrtimit dhe e shqyrton.
3. Raporti i caktohet një departamenti dhe një anëtari të stafit të atij departamenti.
4. Stafi punon mbi problemin dhe përditëson statusin e raportit.
5. Qytetarët e abonuar marrin njoftim për çdo ndryshim statusi.
6. Menaxhmenti ndjek raportet dhe statistikat përmes panelit.

## Veçoritë

### Qytetari

- Regjistrim dhe autentikim.
- Dorëzon raporte me titull, përshkrim, kategori dhe fotografi.
- Shfleton raportet publike dhe i filtron sipas kategorisë dhe statusit.
- Sheh detajet e një raporti dhe ndjek raportet e veta.
- Abonohet në raporte dhe merr njoftime brenda aplikacionit.

### Stafi komunal

- Radha e raporteve për shqyrtim (`Submitted` dhe `InReview`), me filtrim dhe faqosje.
- Shqyrtimi dhe refuzimi i raporteve.
- Caktimi i raporteve te departamentet dhe stafi, si dhe ricaktimi.
- Ndryshimi i statusit vetëm përmes tranzicioneve të lejuara.
- Historiku i statuseve dhe i caktimeve për çdo raport.
- Shënime të brendshme pune.

### Administratori

- Gjithçka që mund të bëjë stafi, në çdo departament.
- Krijimi i departamenteve dhe shikimi i listës së përdoruesve.
- Kalimi i një raporti në departament tjetër.

### Paneli (Dashboard)

- Raportet e grupuara sipas statusit.
- Raportet e grupuara sipas kategorisë.
- Koha mesatare e zgjidhjes së raporteve.

## Cikli jetësor i raportit

Raportet ndjekin një cikël jetësor të kontrolluar:

`Submitted -> InReview -> Assigned -> InProgress -> Resolved`

| Nga          | Në                       |
| ------------ | ------------------------ |
| `Submitted`  | `InReview`, `Rejected`   |
| `InReview`   | `Assigned`, `Rejected`   |
| `Assigned`   | `InProgress`, `Rejected` |
| `InProgress` | `Resolved`               |

- `Resolved` dhe `Rejected` janë statuse finale.
- `Assigned` vendoset vetëm përmes caktimit të raportit.
- Çdo tranzicion tjetër refuzohet me `409 Conflict`.
- Çdo tranzicion i suksesshëm regjistrohet në historikun e raportit dhe u dërgon njoftim abonentëve.

## Arkitektura

PerQytetin ndjek një arkitekturë **Layered Modular Monolith**: një aplikacion i vetëm, i ndarë në tre module funksionale dhe në tre shtresa.

### Shtresat

- **Presentation:** frontend-i React dhe endpoint-et ASP.NET Core Minimal API.
- **Business:** fasadat e moduleve, shërbimet, rregullat e biznesit dhe trajtimi i ngjarjeve.
- **Data:** entitetet dhe aksesi në bazën e të dhënave me Entity Framework Core.

Rrjedha e varësive: `Presentation -> Business -> Data`

**MVC (Model-View-Controller) nuk përdoret.**

### Paternat e dizajnit

- **Facade:** çdo modul ka një pikë të vetme hyrjeje (`ReportFacade`, `OperationsFacade`, `EngagementFacade`).
- **Observer:** modulet lëshojnë ngjarje domeni (`ReportSubmitted`, `ReportStatusChanged`) përmes `IDomainEventDispatcher`, dhe trajtuesit e modulit Abonimet & Agregimi krijojnë njoftimet pa e lidhur atë ngushtë me modulet e tjera.

### Komunikimi mes moduleve

Modulet nuk përdorin klasat e njëri-tjetrit drejtpërdrejt. Ato komunikojnë përmes kontratave:

- `IReportCatalog` (implementuar nga moduli Raportimi): leximi dhe ndryshimi i statusit të raporteve.
- `IOperationsMetrics` (implementuar nga moduli Shqyrtimi): metrikat për panelin.
- Ngjarjet e domenit në `Business/Shared/Events`.

## Modulet dhe përgjegjësitë

| Moduli                | Përgjegjësitë                                                                                                                                    | Përgjegjës      |
| --------------------- | ------------------------------------------------------------------------------------------------------------------------------------------------ | --------------- |
| Raportimi & Publikimi | Dorëzimi i raporteve, kategoritë, fotografitë, raportet publike, filtrimi dhe detajet e raporteve.                                               | Andre Rasi      |
| Shqyrtimi & Zgjidhja  | Radha e shqyrtimit, refuzimi, caktimi dhe ricaktimi, tranzicionet dhe historiku i statusit, departamentet, shënimet e punës, metrikat operative. | Shend Tytynxhiu |
| Abonimet & Agregimi   | Abonimet, njoftimet dhe agregimi i panelit (dashboard).                                                                                          | Ekloan Kalludra |

Çdo anëtar është përgjegjës për modulin e vet në të gjitha shtresat: prezantimi, biznesi dhe të dhënat.

### Paketat dhe klasat sipas anëtarit

| Anëtari         | Paketat (namespace nën `PerQytetin.Api`)                                                                                                                                                                 | Klasat kryesore                                                                                                                                                                                                                                                                                                                                                             |
| --------------- | -------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- | --------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| Andre Rasi      | `Presentation.Reporting`, `Business.Reporting`, `Data.Reporting`, `DTOs.Reporting`, `Mappings`                                                                                                           | `ReportEndpoints`, `ReportPhotoEndpoints`, `CategoryEndpoints`, `IReportFacade`, `ReportFacade`, `ReportService`, `ReportCatalog`, `ReportPhotoService`, `CategoryService`, `Report`, `ReportPhoto`, `Category`, `PhotoStorage`, `ReportMappings`, `ReportPhotoMappings`                                                                                                    |
| Shend Tytynxhiu | `Presentation.Operations`, `Business.Operations`, `Business.Operations.Services`, `Business.Operations.Policies`, `Data.Operations`, `Data.Operations.Seeders`, `DTOs.Operations`, `Mappings.Operations` | `QueueEndpoints`, `StatusEndpoints`, `AssignmentEndpoints`, `DepartmentEndpoints`, `WorkNoteEndpoints`, `IOperationsFacade`, `OperationsFacade`, `StatusService`, `StatusChangeService`, `StatusTransitionPolicy`, `AssignmentService`, `QueueService`, `DepartmentService`, `WorkNoteService`, `OperationsMetrics`, `Department`, `Assignment`, `StatusChange`, `WorkNote` |
| Ekloan Kalludra | `Presentation.Engagement`, `Business.Engagement`, `Business.Engagement.Contracts`, `Business.Engagement.Handlers`, `Data.Engagement`                                                                     | `NotificationEndpoints`, `SubscriptionEndpoints`, `DashboardEndpoints`, `EngagementModule`, `EngagementFacade`, `SubscriptionService`, `NotificationService`, `DashboardService`, `IReportCatalog`, `IOperationsMetrics`, `ReportSubmittedHandler`, `ReportStatusChangedHandler`, `Subscription`, `Notification`, `NotificationType`                                        |

Kodi i përbashkët (autentikimi, përdoruesit, ngjarjet, përjashtimet dhe middleware-i) ndodhet në `Presentation.Shared`, `Business.Shared`, `Data.Shared`, `DTOs.Shared`, `Exceptions` dhe `Middleware`, dhe është përgjegjësi e të gjithë anëtarëve.

## API

| Moduli      | Rrugët kryesore                                                                                      |
| ----------- | ---------------------------------------------------------------------------------------------------- |
| Autentikimi | `/api/auth`, `/api/users` (vetëm Admin)                                                              |
| Raportimi   | `/api/reports`, `/api/my-reports`, `/api/categories`, `/api/report-photos`                           |
| Shqyrtimi   | `/api/queue`, `/api/status`, `/api/assignments`, `/api/departments`, `/api/work-notes`               |
| Abonimet    | `/api/reports/{reportId}/subscription`, `/api/subscriptions`, `/api/notifications`, `/api/dashboard` |

Autentikimi bëhet me cookie të ASP.NET Core Identity. Rolet janë `Citizen`, `Staff` dhe `Admin`. Gabimet kthehen nga `ExceptionHandlingMiddleware`: `400` për rregull biznesi, `403` për mungesë autorizimi, `404` kur nuk gjendet, `409` për tranzicion të palejuar.

## Teknologjitë

### Backend

- C# dhe .NET 10
- ASP.NET Core Minimal APIs
- Entity Framework Core 10 me Npgsql
- PostgreSQL 16 (përmes Docker Compose)
- ASP.NET Core Identity
- OpenAPI
- xUnit me EF Core InMemory për testet

### Frontend

- React 19
- JavaScript
- Vite
- React Router
- oxlint

### Të tjera

- Git dhe GitHub
- GitHub Actions (build dhe teste në çdo push dhe pull request)
- draw.io dhe Mermaid për diagramet

## Struktura e repository-t

```text
PerQytetin/
├── .github/workflows/ci.yml
├── docker-compose.yml          # PostgreSQL 16
├── .env.example
├── PerQytetin.slnx
├── docs/
│   ├── modeli_konceptual/      # Modeli konceptual i secilit anëtar
│   ├── requirements/           # User stories
│   ├── SAD/                    # Software Architecture Document
│   ├── sad/                    # Pjesët e SAD-it sipas anëtarit
│   ├── DDD/                    # Detailed Design Document
│   ├── diagrams/               # Diagramet (Mermaid)
│   ├── diagramet_sekuenciale/  # Diagramet sekuenciale (draw.io)
│   ├── lifecycle/              # Cikli jetësor i raportit
│   └── struktura_moduleve/     # Struktura e moduleve
├── backend/
│   ├── PerQytetin.Api/
│   │   ├── Presentation/   {Reporting, Operations, Engagement, Shared}
│   │   ├── Business/       {Reporting, Operations, Engagement, Shared}
│   │   ├── Data/           {Reporting, Operations, Engagement, Shared}
│   │   ├── DTOs/           {Reporting, Operations, Shared}
│   │   ├── Mappings/
│   │   ├── Exceptions/
│   │   ├── Middleware/
│   │   ├── Migrations/
│   │   └── Program.cs
│   └── PerQytetin.Tests/   {Reporting, Operations, Engagement}
├── frontend/
│   ├── src/
│   │   ├── auth/           # AuthContext
│   │   ├── components/     # Nav
│   │   ├── pages/          # Auth, Home, reports
│   │   ├── api.js
│   │   └── App.jsx
│   └── vite.config.js      # proxy /api dhe /uploads -> localhost:5026
└── README.md
```

## Dokumentimi

| Dokumenti                   | Vendndodhja                                                                                    |
| --------------------------- | ---------------------------------------------------------------------------------------------- |
| Modeli konceptual           | `docs/modeli_konceptual/`                                                                      |
| User stories                | `docs/requirements/`                                                                           |
| SAD (Software Architecture) | `docs/SAD/`, `docs/sad/`                                                                       |
| DDD (Detailed Design)       | `docs/DDD/`                                                                                    |
| Diagramet                   | `docs/diagrams/`, `docs/diagramet_sekuenciale/`, `docs/lifecycle/`, `docs/struktura_moduleve/` |

## Ekzekutimi lokal

### Parakushtet

- .NET SDK 10
- Node.js dhe npm
- Docker (për PostgreSQL)
- Git
- Mjeti EF Core: `dotnet tool install --global dotnet-ef`

### 1. Baza e të dhënave

```bash
cp .env.example .env        # vendos një fjalëkalim në POSTGRES_PASSWORD
docker compose up -d        # PostgreSQL në portin 5433
```

### 2. Backend

```bash
cd backend/PerQytetin.Api
dotnet user-secrets set "ConnectionStrings:Default" "Host=localhost;Port=5433;Database=perqytetin;Username=postgres;Password=<fjalekalimi>"
dotnet ef database update
dotnet run --launch-profile http
```

API-ja hapet në `http://localhost:5026`. Në mjedisin Development, dokumenti OpenAPI gjendet në `/openapi/v1.json`.

Gjatë nisjes krijohen rolet dhe departamentet. Në Development krijohen edhe kategori, përdorues, raporte dhe shënime pune demo. Fjalëkalimi i përdoruesve demo merret nga `Seed:DemoPassword` në `appsettings.Development.json`.

| Roli    | Llogaritë demo                                                        |
| ------- | --------------------------------------------------------------------- |
| Citizen | `citizen@perqytetin.test`, `citizen2@perqytetin.test` ... `citizen4@` |
| Staff   | `staff@perqytetin.test` ... `staff4@` (secili në një departament)     |
| Admin   | `admin@perqytetin.test` ... `admin4@`                                 |

### 3. Frontend

```bash
cd frontend
npm install
npm run dev
```

Frontend-i hapet në `http://localhost:5173` dhe i dërgon kërkesat `/api` dhe `/uploads` te backend-i.

### 4. Testet

```bash
dotnet test PerQytetin.slnx
```

Testet ekzekutohen automatikisht edhe në GitHub Actions.

## Fushëveprimi

Versioni aktual përqendrohet në rrjedhën kryesore: raportimi nga qytetari, shqyrtimi dhe zgjidhja nga stafi, njoftimet dhe paneli.

Jashtë fushëveprimit të MVP-së (për shkak të kohës së kufizuar):

- Njoftimet me email dhe SMS.
- Njoftimet në kohë reale.
- Komentet dhe diskutimet.
- Zbulimi i raporteve të dyfishta me inteligjencë artificiale.
- Kubernetes dhe microservices.
- Integrimi me sistemet reale të komunave.

## Kontribuesit

- Shend Tytynxhiu | ID: 242573278
- Andre Rasi | ID: 242573800
- Ekloan Kalludra | ID: 242573584
