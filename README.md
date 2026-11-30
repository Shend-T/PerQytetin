# PerQytetin

**Njw Platformw Raportimi tw problemeve lidhur me Infrastrukturwn Urbane nw Kosovw**

PerQytetin wshtw njw aplikacion "full-stack", i projektuar pwr tw ndihmuar qytetarwt tw raportojnw problemet e infrastrukturws urbane dhe pwr t'i mundwsuar stafit tw ministrisw sw infrastrukturws qw t'i shqyrtojnw, ndjek dhe t'i zgjidh ato.

Platforma synon tw pwrmirwsojw komunikimin midis qytetarwve dhe ministrisw sw infrastrukturws duke ofruar njw sistem tw centralizuar pwr raportimin e problemeve tw infrastrukturws, monitorimin e progresit tw tyre dhe aksesin nw informacionin pwrkatws.

## Vwshtrimi i pwrgjithshwm i projektit

Qytetarwt mund tw raportojnw probleme tw tilla si ndricimi i dwmtuar i rrugwve, dwmtimi i rrugwve dhe probleme tw tjera tw infrastrukturws urbane. Stafi mund tw shqyrtojw raportet hyrwse, t'ua caktojw ato departamenteve pwrkatwse dhe tw menaxhojw zgjidhjen e tyre.

Platforma gjithashtu ofron njoftime pwr qytetarwt e interesuar dhe njw panel kontrolli qw ofron njw pasqyrw tw pwrgjithshme tw problemeve tw raportuara dhe progresit tw zgjidhjes sw tyre.

### Rrjedha e pwrgjithshme

1. Njw qytetar poston njw problem me infrastrukturwn.
2. Stafi shqyrton raportin e paraqitur.
3. Raporti i caktohet departamentit dhe anwtarit pwrkatws.
4. Stafi punon mbi cwshtjen e raportuar dhe pwrditwson statusin e saj.
5. Qytetarwt marrin njoftime nw lidhje me ndryshimet e statusit.
6. Menaxhmenti mund tw monitorojw raportet dhe statistikat e zgjidhjes pwrmes njw paneli kontrolli.

## Vecoritw (Features)

### Vecoritw e Qytetarit

- Regjistrim dhe autentikim
- Dorwzon raportet e infrastrukturws me pwrshkrime, kategori, vendndodhje dhe fotografi.
- Shfleton publikimet tjera.
- Filtro publikime nw bazw tw kategorisw dhe statusit.
- Abonim pwr raportet dhe merr njoftime brenda aplikacionit.

### Vecoritw e stafit tw ministrisw sw infrastruktures

- Qasje nw njw list tw raporteve komunale.
- Rishikimi dhe refuzimi i raportet e paraqitura.
- Cakton qwshtje nw departamentet adekuate
- Pwrditwson statuset e raporteve pwrmes tranzicioneve tw kontrolluara.
- Shiko historinw e problemeve.
- Shton shwnime tw brendshme tw punws.

### Paneli (Dashboard)

- Shfaq raportet e grupuara sipas statusit.
- Shfaq raportet e grupuara sipas kategorisw.
- Monitoron kohwn mesatare tw zgjidhjes sw raporteve.

## Jeta e Publikimeve

Raportet (Publikimet) ndjekin njw cikwl jetwsor tw kontrolluar:

`Submitted → InReview → Assigned → InProgress → Resolved`

Publikimet mund tw refuzohen edhe gjatw fazave fillestare tw shqyrtimit.

cdo tranzicion i suksesshwm i statusit regjistrohet nw historikun e publikimit. Pwrdoruesit e abonuar marrin njw njoftim brenda aplikacionit kur ndryshon statusi i njw publikimi.

## Arkitektura

PerQytetin ndjek njw arkitekturw **Layered Modular Monolith**.

Aplikacioni wshtw i ndarw nw tre (3) module funksionale.

### Shtresat e Arkitekturws

- **Presentation Layer:** React 'frontend' dhe ASP.NET Core API endpoints.
- **Business Layer:** Application facades, domain services, business rules, and event handling (ide skam qysh me pwrshkru qwto anglisht).
- **Data Layer:** Entity Framework Core dhe aksesi nw bazwn e tw dhwnave.

Rrjedha e punws wshte:

`Presentation → Business → Data`

**MVC (Model-View-Controller) nuk wshtw pwrdorur.**

### Paternat e Dizajnit

Arkitektura pwrshfinw paternat e dizajnit:

- **Facade:** Ofron pika hyrjeje tw thjeshtuara nw secilin modul funksional.
- **Observer:** Lejon qw trajtuesit e njoftimeve tw reagojnw ndaj ngjarjeve tw domenit pa e lidhur ngushtw modulin e Angazhimit me modulet e Raportimit dhe Operacioneve.

## Modulet funksionale (tw shwnuara anglisht)

| Module                | Responsibilities                                                                                                                 | Pwrgjegjws      |
| --------------------- | -------------------------------------------------------------------------------------------------------------------------------- | --------------- |
| Raportimi & Publikimi | Dorwzimi i raporteve, menaxhimi i kategorive, raportet publike, kwrkimi, dhe detajet e raporteve.                                | Andre Rasi      |
| Shqyrtimi & Zgjidhja  | Rishikimi i raportit, refuzimi, caktimi, tranzicionet e statusit, historiku i statusit, shwnimet e punws dhe metrikat operative. | Shend Tytynxhiu |
| Abonimet & Agregimi   | Abonimet, gjenerimi i notifikimeve, agregimi i panelit (dashboard-it)                                                            | Ekloan Kalludra |

### Pwrgjegjwsitw e ekipws

cdo anwtar wshtw pwrgjegjws pwr modulin e tij nw tw gjitha shtresat e prezantimit, biznesit dhe tw dhwnave.

| Emri            | Moduli                | Pwrgjegjwsi tjera |
| --------------- | --------------------- | ----------------- |
| Andre Rasi      | Raportimi & Publikimi | ...               |
| Shend Tytynxhiu | Shqyrtimi & Zgjidhja  | ...               |
| Ekloan Kalludra | Abonimet & Agregimi   | Integrimi i DDD, PostgreSQL (Docker Compose), CI (GitHub Actions), matrica e gjurmueshmërisë |

Autentikimi, struktura e bazws tw dhwnave, etj, janw pwrgjegjwsi tw cdo anwtari.

## Teknologjitw e Pwrdorura (Tech Stack)

### Backend

- ASP.NET Core Web API
- ASP.NET Core Minimal APIs
- C#
- Entity Framework Core
- Npgsql
- PostgreSQL
- ASP.NET Core Identity
- xUnit
- Swagger / OpenAPI

### Frontend

- React
- JavaScript
- Vite
- React Router
- React Hook Form

### Tjera

- Git and GitHub
- GitHub Actions
- PlantUML / draw.io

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

## Fushwveprimi i projektit

Publikimi fillestar pwrqendrohet nw rrjedhwn thelbwsore tw punws pwr raportim dhe zgjidhjen e problemeve nga qytetari nw bashki.

Mw poshtw janw jashtw fushwveprimit tw MVP-sw aktuale (duke marrw parasysh kohwn e limituar):

- Notifikimet pwrmes Email and SMS.
- 'Real-time' notifikime.
- Komentet, diskutimet.
- Zbulimi i publikimeve tw dyfishta bazuar nw inteligjencwn artificiale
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
