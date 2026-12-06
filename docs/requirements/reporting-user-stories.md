# Raportimi & Publikimi — Rastet e përdorimit (User Stories) dhe kriteret e pranimit

**Përgjegjësi i modulit:** Andre Rasi (Anëtari A)  
**Moduli:** Raportimi & Publikimi — Reporting & Discovery  
**Statusi:** Draft i Ditës 1 — do të finalizohet bashkë me fushëveprimin e MVP-së

---

## 1. Qëllimi i modulit

Raportimi & Publikimi i mundëson qytetarit të paraqesë një problem të infrastrukturës urbane dhe
ta ndjekë gjendjen e tij. Moduli mbulon dorëzimin e raportit, kategoritë, fotografinë, vendndodhjen,
listimin publik, kërkimin me filtra dhe raportet e qytetarit.

Moduli nuk merret me caktimin e raporteve ose me ndryshimin e statusit. Këto i bën moduli Shqyrtimi &
Zgjidhja. Pas dorëzimit të suksesshëm, Raportimi publikon ngjarjen `ReportSubmitted` që të njoftojë
modulin Abonimet & Agregimi.

## 2. Aktorët

| Aktori | Çfarë bën në këtë modul |
|---|---|
| Qytetari | Dorëzon raport, shikon raportet publike dhe i menaxhon raportet e veta |
| Vizitori anonim | Shikon listën, hartën dhe detajet e raporteve publike |
| Stafi / Administratori | Mund të shohë raportet publike; ndryshimet operative i bën moduli Shqyrtimi & Zgjidhja |
| Sistemi | Krijon kodin e referencës, e vendos statusin fillestar dhe publikon `ReportSubmitted` |

## 3. Rastet e përdorimit

### Dorëzimi i raportit

**REP-01 — Dorëzimi i një raporti të ri**

Si qytetar, dua të dorëzoj një problem me titull, përshkrim, kategori, vendndodhje dhe fotografi,
që problemi të regjistrohet dhe të shqyrtohet.

- Kur jam i kycur si Citizen dhe të dhënat janë të vlefshme, raporti ruhet me statusin `Submitted`.
- Sistemi i jep raportit një `referenceCode` unik dhe ma shfaq atë pas dorëzimit.
- Raporti lidhet me qytetarin që e ka dorëzuar dhe me kategorinë e zgjedhur.
- `createdAt` vendoset nga sistemi, jo nga formulari.
- Pas ruajtjes së suksesshme publikohet një ngjarje `ReportSubmitted`.
- Nëse ndonjë nga të dhënat e detyrueshme mungon, raporti nuk dorëzohet dhe shfaqet mesazhi përkatës.

**REP-02 — Zgjedhja e vendndodhjes**

Si qytetar, dua të zgjedh vendndodhjen e problemit në hartë, që stafi të dijë saktë se ku është
problemi.

- Klikimi në hartë plotëson `latitude` dhe `longitude`.
- Koordinatat mund të korigjohen para dorëzimit.
- `latitude` duhet të jetë nga -90 deri në 90 dhe `longitude` nga -180 deri në 180.
- Nëse koordinatat mungojnë ose janë jashtë kufijve, raporti nuk pranohet.
- Vendndodhja e zgjedhur shfaqet në detajet e raportit publik.

**REP-03 — Ngarkimi i fotografisë**

Si qytetar, dua të bashkëngjis një fotografi, që problemi të shihet më qartë.

- Raporti pranon një fotografi JPG ose PNG.
- Fotografia duhet të jetë skedar i vlefshëm dhe nuk duhet të kalojë kufirin e madhësisë së vendosur
  nga sistemi.
- Lloji ose përmbajtja e pavlefshme refuzohet dhe shfaqet mesazh i thjeshtë gabimi.
- Fotografia lidhet vetëm me raportin përkatës.
- Nëse fotografia nuk pranohet, nuk krijohet raport i pjesshëm.

### Raportet publike

**REP-04 — Shikimi i listës publike**

Si vizitor ose qytetar, dua të shoh problemet e raportuara, që të di se cfarë është raportuar në
qytet.

- Lista publike mund të shihet pa u kycur.
- Secili element shfaq `referenceCode`, titullin, kategorinë, statusin dhe datën e krijimit.
- Raportet më të rinjë shfaqen në fillim.
- Raportet `Rejected` nuk shfaqen në listën publike.
- Nëse nuk ka raporte, shfaqet mesazhi "Nuk ka raporte për t'u shfaqur."

**REP-05 — Filtrimi sipas kategorisë dhe statusit**

Si përdorues, dua t'i filtroj raportet, që të gjej më lehtë problemet që më interesojne.

- Lista mund të filtrohet sipas një kategorie aktive.
- Lista mund të filtrohet sipas statusit publik.
- Filtrat e kategorisë dhe statusit mund të përdoren bashkë.
- Rezultatet përmbajnë vetëm raportet që i plotësojne filtrat.
- Nëse nuk ka rezultate, shfaqet "Nuk u gjet asnjë raport me këto filtra."

**REP-06 — Faqezimi i raporteve**

Si përdorues, dua që lista të ndahet në faqe, që të mos ngarkohen të gjitha raportet njëherësh.

- Lista shfaq 20 raporte për faqe.
- Mund të kaloj në faqen paraprake ose të radhës kur ato ekzistojne.
- Ndryshimi i filtrit e kthen listën në faqen e parë.
- Faqezimi përdoret edhe kur lista është e filtruar.
- Faqja dhe rezultatet i përgjigjen kërkesës aktuale.

**REP-07 — Shikimi i raporteve në hartë**

Si përdorues, dua t'i shoh raportet në hartë, që të kuptoj se në cilat zona ka probleme.

- Cdo raport publik shfaqet si pikë sipas koordinatave të veta.
- Zgjedhja e një pike hap detajet e raportit përkatës.
- Raportet `Rejected` nuk shfaqen në hartën publike.
- Harta dhe lista përdorin të njëjtin filtër aktiv.
- Nëse nuk ka raporte për filtrin e zgjedhur, harta shfaqet pa pika.

### Detajet dhe raportet e mia

**REP-08 — Shikimi i detajeve të raportit**

Si përdorues, dua të shoh të gjitha të dhënat publike të një raporti, që të kuptoj problemin dhe
gjendjen aktuale.

- Faqja shfaq kodin e referencës, titullin, përshkimin, kategorinë, statusin, koordinatat, fotografinë
  dhe datën e krijimit.
- Raporti publik mund të shihet pa u kycur.
- Kërkesa për raport që nuk ekziston kthen 404.
- Raporti `Rejected` nuk i shfaqet vizitorit ose qytetarit tjetër.
- Shënimet e brendshme të punës nuk shfaqen në këtë faqe.

**REP-09 — Shikimi i raporteve të mia**

Si qytetar, dua t'i shoh raportet që i kam dorëzuar, që t'i ndjek pa i kërkuar në listën publike.

- Faqja "Raportet e mia" kerkon qytetar të kycur.
- Shfaqen vetëm raportet e përdoruesit aktual, duke përshirë edhe ato `Rejected`.
- Raportet renditen nga më i riu dhe shfaqen me 20 për faqe.
- Secili raport shfaq kodin e referencës, titullin, statusin dhe datën e krijimit.
- Qytetari nuk mund t'i shohë raportet e përdoruesit tjetër duke ndryshuar kërkesën.

**REP-10 — Përdorja e kategorive aktive**

Si qytetar, dua të zgjedh një kategori aktive, që raporti të regjistrohet në llojin e duhur të
problemit.

- Formulari dhe filtri shfaqin vetëm kategoritë aktive.
- Cdo kategori ka emrin dhe përshkimin e saj.
- Raporti duhet të lidhet me një kategori ekzistuese dhe aktive.
- Nëse kategoria është caktivizuar para dorëzimit, raporti nuk pranohet me atë kategori.
- Caktivizimi i kategorisë nuk i fshin raportet e mparshme.

## 4. Rregullat e biznesit

| ID | Rregulli |
|---|---|
| BR-R1 | Vetëm përdoruesi me rolin Citizen mund të dorëzojë raport. |
| BR-R2 | Titulli, përshkimi, kategoria, koordinatat dhe një fotografi JPG/PNG janë të detyrueshme. |
| BR-R3 | Kategoria duhet të ekzistojë dhe të jetë aktive në momentin e dorëzimit. |
| BR-R4 | Cdo raport i ri nis me statusin `Submitted` dhe merr një `referenceCode` unik. |
| BR-R5 | Dorëzimi i suksesshëm publikon një `ReportSubmitted`; dorëzimi i refuzuar nuk publikon ngjarje. |
| BR-R6 | Raportet `Rejected` nuk janë publike, por mbeten të dukshme për raportuesin dhe stafin. |
| BR-R7 | Qytetari i shikon vetëm raportet e veta në "Raportet e mia". |
| BR-R8 | Nëse dorëzimi deshton, nuk ruhet raport ose fotografi e pjesshme. |
| BR-R9 | Ndryshimet e statusit dhe caktimet nuk bënen nga ky modul. |
| BR-R10 | Shënimet e brendshme të punës nuk shfaqen kurrë në pamjet publike. |

## 5. Gjendjet e dukshme nga jashtë

- Para dorëzimit raporti nuk ekziston.
- Pas validimit dhe ruajtjes raporti është `Submitted`.
- Raportet që nuk janë `Rejected` mund të shfaqen publikisht.
- Raporti `Rejected` nuk është publik, por mbetet i dukshëm për raportuesin.
- Statusi mund të ndryshojë vetëm nga moduli Shqyrtimi & Zgjidhja.

## 6. Bashkëpuna me modulet tjera

Ngjarja që ofrohet nga Raportimi:

```csharp
public record ReportSubmitted(
    int ReportId, string ReferenceCode, int CitizenId,
    int CategoryId, DateTime SubmittedAt);
```

Ndërfaqja që ofrohet për modulet tjera:

```csharp
public interface IReportCatalog
{
    Task<bool> IsPublicAsync(int reportId, CancellationToken ct);
    Task<IReadOnlyList<CategoryCount>> GetCountsByCategoryAsync(CancellationToken ct);
}
```

- `IsPublicAsync` i nevojitet modulit Abonimet & Agregimi para abonimit në një raport.
- `GetCountsByCategoryAsync` i nevojitet panelit për statistikat sipas kategorisë.
- `ReportSubmitted` i nevojitet modulit Abonimet & Agregimi për abonimin automatik të raportuesit dhe
  njoftimin `ReportReceived`.
- Këto janë marrëveshjet fillestare me Shendin dhe Ekloanin dhe mund të rishikohen para implementimit.

## 7. Jashtë fushëveprimit (MVP)

Komentet, votimi, ndarja në rrjete sociale, zbulimi automatik i raporteve të dyfishta, integrimi me
sistemet reale komunale dhe aplikacioni mobil. Ndryshimi i statusit, caktimi i departamentit dhe
shënimet e punës i takojne modulit Shqyrtimi & Zgjidhja.

## 8. Gjurmueshmëria fillestare

| Rasti | Klasat konceptuale | Pjesa e planit |
|---|---|---|
| REP-01–03 | Report, Category, ReportPhoto, User | Dorëzimi i raportit |
| REP-04–07 | Report, Category | Lista, filtrat, faqezimi dhe harta |
| REP-08–09 | Report, ReportPhoto, User | Detajet dhe "Raportet e mia" |
| REP-10 | Category, Report | Menaxhimi i kategorive aktive |
