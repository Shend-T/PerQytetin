# Abonimet & Agregimi — Rastet e përdorimit (User Stories) dhe kriteret e pranimit

**Përgjegjës i modulit:** Ekloan Kalludra (Anëtari C)
**Moduli:** Abonimet & Agregimi — Engagement & Insights (abonimet, njoftimet brenda aplikacionit, paneli)
**Statusi:** Përditësuar me kodin (Java 2) — emrat përputhen me `Business/Engagement` dhe `Presentation/Engagement`

---

## 1. Qëllimi i modulit

Abonimet & Agregimi i mban përdoruesit të informuar për raportet që u interesojnë dhe i
jep stafit të ministrisë një pasqyrë të përgjithshme të punës së sistemit. Moduli **nuk**
ndryshon të dhënat e raporteve. Ai vetëm **vëzhgon** ngjarjet nga modulet Raportimi dhe
Shqyrtimi dhe **lexon** metrikat përmes ndërfaqeve që ato ofrojnë.

## 2. Aktorët

| Aktori | Çfarë bën në këtë modul |
|---|---|
| Qytetari | Abonohet/çabonohet në raporte, lexon njoftimet |
| Stafi i ministrisë | Shikon panelin; mund të marrë edhe njoftime për raportet ku është abonuar |
| Administratori | Shikon panelin |
| Sistemi (vëzhguesi i ngjarjeve) | Krijon abonime dhe njoftime kur arrijnë ngjarjet |
| Vizitori anonim | Nuk ka qasje në këtë modul |

## 3. Rastet e përdorimit

### Abonimet

**ENG-01 — Abonim automatik për raportuesin**
Si qytetar, dua të abonohem automatikisht në raportin që dorëzoj, që të informohem për
progresin e tij pa bërë asgjë shtesë.

- Kur qytetari dorëzon me sukses një raport
  dhe ngjarja `ReportSubmitted` trajtohet,
  atëherë ekziston një abonim aktiv për atë qytetar dhe raport.
- Qytetari merr një njoftim të llojit `ReportReceived` me kodin e referencës së raportit.
- Nëse ngjarja trajtohet dy herë për të njëjtin raport, prapë ekziston vetëm një abonim.

**ENG-02 — Abonimi në një raport publik**
Si qytetar, dua të ndjek një raport publik të dorëzuar nga dikush tjetër, që ta di kur
rregullohet një problem në lagjen time.

- Kur jam i kyçur dhe raporti ekziston dhe është publik,
  dhe klikoj "Ndiq",
  atëherë krijohet një abonim aktiv dhe butoni ndryshon në "Mos ndiq".
- Abonimi në një raport që e ndjek tashmë kthen sukses dhe nuk krijon dyfishim.
- Abonimi në një raport të refuzuar ose që nuk ekziston kthen 404 dhe nuk krijon asgjë.
- Përdoruesit anonimë e shohin butonin të çaktivizuar me tekstin "Kyçu për të ndjekur".

**ENG-03 — Çabonimi**
Si qytetar, dua të ndaloj së ndjekuri një raport, që të mos marr më përditësime për të.

- Kur kam një abonim aktiv
  dhe klikoj "Mos ndiq",
  atëherë abonimi fshihet dhe nuk marr më njoftime për atë raport.
- Njoftimet ekzistuese për atë raport mbeten në listën time.
- Çabonimi kur nuk jam i abonuar kthen sukses dhe nuk ndryshon asgjë.

**ENG-04 — Shikimi i abonimeve të mia**
Si qytetar, dua të shoh cilat raporte i ndjek, që t'i menaxhoj.

- Lista shfaq kodin e referencës, titullin, statusin aktual dhe datën e abonimit.
- Më të rejat në fillim, me faqe (20 për faqe).
- Shoh vetëm abonimet e mia.

### Njoftimet

**ENG-05 — Njoftim kur ndryshon statusi**
Si abonent, dua të marr njoftim kur ndryshon statusi i një raporti, që ta di çfarë po
ndodh me të.

- Kur një raport ka N abonentë aktivë
  dhe trajtohet një ngjarje e suksesshme `ReportStatusChanged`,
  atëherë krijohen saktësisht N njoftime — një për secilin abonent.
- Njoftimi përmban kodin e referencës, statusin e ri dhe kohën e ndryshimit.
- Shënimi i stafit përfshihet vetëm nëse është i shënuar si publik (shënimet e brendshme
  të punës nuk shfaqen kurrë).
- Një tranzicion i pavlefshëm/i refuzuar nuk publikon ngjarje, prandaj nuk krijohet njoftim.
- Anëtari i stafit që e bëri ndryshimin nuk njoftohet për veprimin e vet.

**ENG-06 — Shikimi i njoftimeve të mia**
Si përdorues i kyçur, dua t'i shoh njoftimet e mia, që të jem në dijeni për përditësimet.

- Më të rejat në fillim, me faqe (20 për faqe).
- Njoftimet e palexuara dallohen vizualisht nga ato të lexuara.
- Klikimi i një njoftimi hap faqen e detajeve të raportit dhe e shënon si të lexuar.
- Kur lista është bosh: "Nuk keni ende njoftime."

**ENG-07 — Numëruesi i të palexuarave**
Si përdorues i kyçur, dua të shoh sa njoftime të palexuara kam, që t'i vërej përditësimet e reja.

- Shiriti i navigimit shfaq një shenjë me numrin e të palexuarave; fshihet kur numri është 0.
- Numrat mbi 99 shfaqen si "99+".
- Numri rifreskohet gjatë navigimit dhe të paktën çdo 60 sekonda (polling — pa
  real-time/SignalR në MVP).

**ENG-08 — Shënimi i një njoftimi si të lexuar**
Si përdorues, dua ta shënoj një njoftim si të lexuar, që numri i të palexuarave të jetë i saktë.

- Kur njoftimi është imi
  dhe e shënoj si të lexuar,
  atëherë `isRead = true` dhe numri i të palexuarave zvogëlohet për një.
- Shënimi i një njoftimi tashmë të lexuar nuk ndryshon asgjë dhe kthen sukses.

**ENG-09 — Shëno të gjitha si të lexuara**
Si përdorues, dua t'i shënoj të gjitha njoftimet e mia si të lexuara njëherësh.

- Të gjitha njoftimet e mia të palexuara bëhen të lexuara; shenja zhduket.
- Njoftimet e përdoruesve të tjerë nuk preken.

**ENG-10 — Privatësia e njoftimeve**
Si përdorues, dua që njoftimet e mia të jenë private.

- Kërkesa për të lexuar ose ndryshuar njoftimin e një përdoruesi tjetër kthen 404 (pa
  zbuluar se ekziston) dhe nuk ndryshon asgjë.
- Kërkesat anonime në çdo endpoint të njoftimeve kthejnë 401.

### Paneli (Dashboard)

**ENG-11 — Raportet sipas statusit**
Si staf i ministrisë, dua të shoh sa raporte janë në secilin status, që ta shoh ngarkesën e punës.

- Shfaqet numri për çdo status: Submitted, InReview, Assigned, InProgress, Resolved, Rejected.
- Statuset pa raporte shfaqen me 0, nuk fshihen.
- Të dhënat vijnë nga `IOperationsMetrics`.

**ENG-12 — Raportet sipas kategorisë**
Si staf i ministrisë, dua të shoh sa raporte ka për secilën kategori, që ta di cilat
probleme të infrastrukturës janë më të shpeshta.

- Shfaqet çdo kategori aktive me numrin e raporteve, e renditur nga më e madhja.
- Të dhënat vijnë nga `IReportCatalog` (moduli Raportimi).

**ENG-13 — Koha mesatare e zgjidhjes**
Si staf i ministrisë, dua të shoh kohën mesatare nga dorëzimi deri te zgjidhja, që ta mas
performancën.

- Llogaritet vetëm nga raportet me status Resolved.
- Shfaqet në ditë dhe orë (p.sh. "3 d 4 h").
- Nëse ende nuk ka raporte të zgjidhura, shfaqet "Ende nuk ka raporte të zgjidhura" në vend të 0.

**ENG-14 — Qasja në panel**
Si administrator, dua që vetëm stafi dhe administratorët ta shohin panelin.

- Rolet Staff dhe Admin marrin 200.
- Citizen merr 403; anonimi merr 401.
- Linku i panelit fshihet për qytetarët në UI.
- Paneli ngarkohet brenda 2 sekondave me të dhënat e shumta testuese (skenari i cilësisë C1).

## 4. Rregullat e biznesit

| ID | Rregulli |
|---|---|
| BR-E1 | Më së shumti një abonim aktiv për (user, report). |
| BR-E2 | Një ndryshim i suksesshëm statusi → saktësisht një njoftim për çdo abonent aktiv. |
| BR-E3 | Njoftimet krijohen vetëm nga vëzhguesit e ngjarjeve, kurrë drejtpërdrejt nga UI. |
| BR-E4 | Përdoruesi mund t'i lexojë ose ndryshojë vetëm njoftimet dhe abonimet e veta. |
| BR-E5 | Moduli nuk ndryshon kurrë statusin ose të dhënat e raportit. |
| BR-E6 | Shënimet e brendshme të punës nuk shfaqen kurrë në njoftime. |

## 5. Gjendjet e dukshme nga jashtë

- **Abonimi:** `Unsubscribed` → `Subscribed` → `Unsubscribed`
- **Njoftimi:** `Unread` → `Read` (vetëm në një drejtim)

## 6. Çfarë i nevojitet këtij moduli nga modulet tjera

Duhet të merremi vesh me Andren (Raportimi) dhe Shendin (Shqyrtimi) në Ditën 1–2, që
askush të mos bllokohet në Javën 2.

**Ngjarjet që konsumohen (paterni Observer):**

```csharp
// publikohet nga Raportimi (Andre)
public record ReportSubmitted(
    int ReportId, string ReferenceCode, int CitizenId,
    int CategoryId, DateTime SubmittedAt);

// publikohet nga Shqyrtimi (Shend)
public record ReportStatusChanged(
    int ReportId, string ReferenceCode,
    ReportStatus FromStatus, ReportStatus ToStatus,
    int ChangedByUserId, DateTime ChangedAt, string? PublicNote);
```

**Ndërfaqet e kërkuara:**

```csharp
// ofrohet nga Shqyrtimi (Shend)
public interface IOperationsMetrics
{
    Task<IReadOnlyDictionary<ReportStatus, int>> GetCountsByStatusAsync(CancellationToken ct);
    Task<TimeSpan?> GetAverageResolutionTimeAsync(CancellationToken ct);
}

// ofrohet nga Raportimi (Andre)
public interface IReportCatalog
{
    Task<bool> IsPublicAsync(int reportId, CancellationToken ct);
    Task<IReadOnlyList<CategoryCount>> GetCountsByCategoryAsync(CancellationToken ct);
}
```

## 7. Endpoint-et (Minimal API — pa controllers)

Të implementuara në `backend/PerQytetin.Api/Presentation/Engagement/`. Çdo endpoint thërret vetëm `IEngagementFacade`.

| Metoda | Rruga | Rasti | Roli | Metoda në `IEngagementFacade` |
|---|---|---|---|---|
| POST | `/api/reports/{reportId}/subscription` | ENG-02 | I kyçur | `SubscribeAsync` |
| DELETE | `/api/reports/{reportId}/subscription` | ENG-03 | I kyçur | `UnsubscribeAsync` |
| GET | `/api/subscriptions?page=` | ENG-04 | I kyçur | `GetMySubscriptionsAsync` |
| GET | `/api/notifications?page=` | ENG-06 | I kyçur | `GetMyNotificationsAsync` |
| GET | `/api/notifications/unread-count` | ENG-07 | I kyçur | `GetUnreadCountAsync` |
| PATCH | `/api/notifications/{notificationId}/read` | ENG-08, ENG-10 | I kyçur (pronari) | `MarkNotificationReadAsync` |
| PATCH | `/api/notifications/read-all` | ENG-09 | I kyçur | `MarkAllReadAsync` |
| GET | `/api/dashboard` | ENG-11–14 | Staff, Admin | `GetDashboardAsync` |

Vëzhguesit (pa endpoint): `ReportSubmittedHandler` (ENG-01) dhe `ReportStatusChangedHandler` (ENG-05).

## 8. Jashtë fushëveprimit (MVP)

Njoftimet me Email/SMS, push notifications, real-time SignalR, preferencat e njoftimeve
sipas llojit, eksportimi i të dhënave të panelit, filtrat sipas datave, grafikët përtej
shiritave të thjeshtë dhe numrave.

## 9. Gjurmueshmëria (fillestare)

| Rasti | Klasat konceptuale | Skenari i cilësisë |
|---|---|---|
| ENG-01–04 | Subscription, User, Report | — |
| ENG-05 | Notification, Subscription, StatusChange | C2 (saktësisht një njoftim për abonent) |
| ENG-06–10 | Notification, User | Siguria (qasje vetëm për pronarin) |
| ENG-11–14 | Report, Category, StatusChange | C1 (paneli ≤ 2 s) |
