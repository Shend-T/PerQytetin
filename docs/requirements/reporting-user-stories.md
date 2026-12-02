# Raportimi & Publikimi — Rastet e pwrdorimit (User Stories) dhe kriteret e pranimit

**Pwrgjegjwsi i modulit:** Andre Rasi (Anwtari A)  
**Moduli:** Raportimi & Publikimi — Reporting & Discovery  
**Statusi:** Draft i Ditws 1 — do tw finalizohet bashkw me fushwveprimin e MVP-sw

---

## 1. Qwllimi i modulit

Raportimi & Publikimi i mundwson qytetarit tw paraqesw njw problem tew infrastrukturws urbane dhe
ta ndjekw gjendjen e tij. Moduli mbulon dorwzimin e raportit, kategoritw, fotografinw, vendndodhjen,
listimin publik, kwrkimin me filtra dhe raportet e qytetarit.

Moduli nuk merret me caktimin e raporteve ose me ndryshimin e statusit. Kato i bwn moduli Shqyrtimi &
Zgjidhja. Pas dorwzimit tw suksesshwm, Raportimi publikon ngjarjen `ReportSubmitted` qw tw njoftojw
modulin Abonimet & Agregimi.

## 2. Aktorwt

| Aktori | Cfarw bwn nw kwtw modul |
|---|---|
| Qytetari | Dorwzon raport, shikon raportet publike dhe i menaxhon raportet e veta |
| Vizitori anonim | Shikon listwn, hartwn dhe detajet e raporteve publike |
| Stafi / Administratori | Mund tw shohw raportet publike; ndryshimet operative i bwn moduli Shqyrtimi & Zgjidhja |
| Sistemi | Krijon kodin e referencws, e vendos statusin fillestar dhe publikon `ReportSubmitted` |

## 3. Rastet e pwrdorimit

### Dorwzimi i raportit

**REP-01 — Dorwzimi i njw raporti tw ri**

Si qytetar, dua tw dorwzoj njw problem me titull, pwrshkrim, kategori, vendndodhje dhe fotografi,
qw problemi tw regjistrohet dhe tw shqyrtohet.

- Kur jam i kycur si Citizen dhe tew dhwnat janw tw vlefshme, raporti ruhet me statusin `Submitted`.
- Sistemi i jep raportit njw `referenceCode` unik dhe ma shfaq atw pas dorwzimit.
- Raporti lidhet me qytetarin qw e ka dorwzuar dhe me kategorinw e zgjedhur.
- `createdAt` vendoset nga sistemi, jo nga formulari.
- Pas ruajtjes sw suksesshme publikohet njw ngjarje `ReportSubmitted`.
- Nwse ndonjw nga tew dhwnat e detyrueshme mungon, raporti nuk dorwzohet dhe shfaqet mesazhi pwrkatws.

**REP-02 — Zgjedhja e vendndodhjes**

Si qytetar, dua tw zgjedh vendndodhjen e problemit nw hartw, qw stafi tw dijw saktw se ku wshtw
problemi.

- Klikimi nw hartw plotwson `latitude` dhe `longitude`.
- Koordinatat mund tw korigjohen para dorwzimit.
- `latitude` duhet tw jetw nga -90 deri nw 90 dhe `longitude` nga -180 deri nw 180.
- Nwse koordinatat mungojnw ose janw jashtw kufijve, raporti nuk pranohet.
- Vendndodhja e zgjedhur shfaqet nw detajet e raportit publik.

**REP-03 — Ngarkimi i fotografisw**

Si qytetar, dua tw bashkwngjis njw fotografi, qw problemi tw shihet mw qartw.

- Raporti pranon njw fotografi JPG ose PNG.
- Fotografia duhet tw jetw skedar i vlefshwm dhe nuk duhet tw kalojw kufirin e madhwsisw sw vendosur
  nga sistemi.
- Lloji ose pwrmbajtja e pavlefshme refuzohet dhe shfaqet mesazh i thjeshtw gabimi.
- Fotografia lidhet vetwm me raportin pwrkatws.
- Nwse fotografia nuk pranohet, nuk krijohet raport i pjesshwm.

### Raportet publike

**REP-04 — Shikimi i listws publike**

Si vizitor ose qytetar, dua tw shoh problemet e raportuara, qw tw di se cfarw wshtw raportuar nw
qytet.

- Lista publike mund tw shihet pa u kycur.
- Secili element shfaq `referenceCode`, titullin, kategorinw, statusin dhe datwn e krijimit.
- Raportet mw tw rinjw shfaqen nw fillim.
- Raportet `Rejected` nuk shfaqen nw listwn publike.
- Nwse nuk ka raportew, shfaqet mesazhi "Nuk ka raporte pwr t'u shfaqur."

**REP-05 — Filtrimi sipas kategorisw dhe statusit**

Si pwrdorues, dua t'i filtroj raportet, qw tw gjej mw lehtw problemet qw mw interesojne.

- Lista mund tw filtrohet sipas njw kategorie aktive.
- Lista mund tw filtrohet sipas statusit publik.
- Filtrat e kategorisw dhe statusit mund tw pwrdo ren bashkw.
- Rezultatet permbajne vetwm raportet qw i plotwsojne filtrat.
- Nwse nuk ka rezultate, shfaqet "Nuk u gjet asnjw raport me kato filtra."

**REP-06 — Faqezimi i raporteve**

Si pwrdorues, dua qw lista tw ndahet nw faqe, qw tw mos ngarkohen tew gjitha raportet njwherwsh.

- Lista shfaq 20 raporte pwr faqe.
- Mund tw kaloj nw faqen paraprake ose tw radhws kur ato ekzistojne.
- Ndryshimi i filtrit e kthen listwn nw faqen e parw.
- Faqezimi pwrdo ret edhe kur lista wshtw e filtruar.
- Faqja dhe rezultatet i pwrgjigjen kwrkesws aktuale.

**REP-07 — Shikimi i raporteve nw hartw**

Si pwrdorues, dua t'i shoh raportet nw hartw, qw tw kuptoj se nw cilat zona ka probleme.

- Cdo raport publik shfaqet si pikw sipas koordinatave tw veta.
- Zgjedhja e njw pike hap detajet e raportit pwrkatws.
- Raportet `Rejected` nuk shfaqen nw hartwn publike.
- Harta dhe lista pwrdorin tew njwjtin filtwr aktiv.
- Nwse nuk ka raporte pwr filtrin e zgjedhur, harta shfaqet pa pika.

### Detajet dhe raportet e mia

**REP-08 — Shikimi i detajeve tw raportit**

Si pwrdorues, dua tw shoh tew gjitha tew dhwnat publike tw njw raporti, qw tw kuptoj problemin dhe
gjendjen aktuale.

- Faqja shfaq kodin e referencws, titullin, pwrshkimin, kategorinw, statusin, koordinatat, fotografinw
  dhe datwn e krijimit.
- Raporti publik mund tw shihet pa u kycur.
- Kwrkesa pwr raport qw nuk ekziston kthen 404.
- Raporti `Rejected` nuk i shfaqet vizitorit ose qytetarit tjetwr.
- Shwnimet e brendshme tw punws nuk shfaqen nw kwtw faqe.

**REP-09 — Shikimi i raporteve tw mia**

Si qytetar, dua t'i shoh raportet qw i kam dorwzuar, qw t'i ndjek pa i kwrkuar nw listwn publike.

- Faqja "Raportet e mia" kerkon qytetar tw kycur.
- Shfaqen vetwm raportet e pwrdoruesit aktual, duke pwrshirw edhe ato `Rejected`.
- Raportet renditen nga mw i riu dhe shfaqen me 20 pwr faqe.
- Secili raport shfaq kodin e referencws, titullin, statusin dhe datwn e krijimit.
- Qytetari nuk mund t'i shohw raportet e pwrdoruesit tjetwr duke ndryshuar kwrkeswn.

**REP-10 — Pwrdorja e kategorive aktive**

Si qytetar, dua tw zgjedh njw kategori aktive, qw raporti tw regjistrohet nw llojin e duhur tw
problemit.

- Formulari dhe filtri shfaqin vetwm kategoritw aktive.
- Cdo kategori ka emrin dhe pwrshkimin e saj.
- Raporti duhet tw lidhet me njw kategori ekzistuese dhe aktive.
- Nwse kategoria wshtw caktivizuar para dorwzimit, raporti nuk pranohet me atw kategori.
- Caktivizimi i kategorisw nuk i fshin raportet e mparshme.

## 4. Rregullat e biznesit

| ID | Rregulli |
|---|---|
| BR-R1 | Vetwm pwrdoruesi me rolin Citizen mund tw dorwzojw raport. |
| BR-R2 | Titulli, pwrshkimi, kategoria, koordinatat dhe njw fotografi JPG/PNG janw tw detyrueshme. |
| BR-R3 | Kategoria duhet tw ekzistojw dhe tw jetw aktive nw momentin e dorwzimit. |
| BR-R4 | Cdo raport i ri nis me statusin `Submitted` dhe merr njw `referenceCode` unik. |
| BR-R5 | Dorwzimi i suksesshwm publikon njw `ReportSubmitted`; dorwzimi i refuzuar nuk publikon ngjarje. |
| BR-R6 | Raportet `Rejected` nuk janw publike, por mbeten tw dukshme pwr raportuesin dhe stafin. |
| BR-R7 | Qytetari i shikon vetwm raportet e veta nw "Raportet e mia". |
| BR-R8 | Nwse dorwzimi deshton, nuk ruhet raport ose fotografi e pjesshme. |
| BR-R9 | Ndryshimet e statusit dhe caktimet nuk bwnen nga ky modul. |
| BR-R10 | Shwnimet e brendshme tw punws nuk shfaqen kurrw nw pamjet publike. |

## 5. Gjendjet e dukshme nga jashtw

- Para dorwzimit raporti nuk ekziston.
- Pas validimit dhe ruajtjes raporti wshtw `Submitted`.
- Raportet qw nuk janw `Rejected` mund tw shfaqen publikisht.
- Raporti `Rejected` nuk wshtw publik, por mbetet i dukshwm pwr raportuesin.
- Statusi mund tw ndryshojw vetwm pwr me shtjellw procedurws nga moduli Shqyrtimi & Zgjidhja.

## 6. Bashkwpuna me modulet tjera

Ngjarja qw ofrohet nga Raportimi:

```csharp
public record ReportSubmitted(
    int ReportId, string ReferenceCode, int CitizenId,
    int CategoryId, DateTime SubmittedAt);
```

Ndwrfaqja qw ofrohet pwr modulet tjera:

```csharp
public interface IReportCatalog
{
    Task<bool> IsPublicAsync(int reportId, CancellationToken ct);
    Task<IReadOnlyList<CategoryCount>> GetCountsByCategoryAsync(CancellationToken ct);
}
```

- `IsPublicAsync` i nevojitet modulit Abonimet & Agregimi para abonimit nw njw raport.
- `GetCountsByCategoryAsync` i nevojitet panelit pwr statistikat sipas kategorisw.
- `ReportSubmitted` i nevojitet modulit Abonimet & Agregimi pwr abonimin automatik tw raportuesit dhe
  njoftimin `ReportReceived`.
- Kto janw marrwveshjet fillestare me Shendin dhe Ekloanin dhe mund tw rishikohen para implementimit.

## 7. Jashtw fushwveprimit (MVP)

Komentet, votimi, ndarja nw rrjete sociale, zbulimi automatik i raporteve tw dyfishta, integrimi me
sistemet reale komunale dhe aplikacioni mobil. Ndryshimi i statusit, caktimi i departamentit dhe
shwnimet e punws i takojne modulit Shqyrtimi & Zgjidhja.

## 8. Gjurmueshmwria fillestare

| Rasti | Klasat konceptuale | Pjesa e planit |
|---|---|---|
| REP-01–03 | Report, Category, ReportPhoto, User | Dorwzimi i raportit |
| REP-04–07 | Report, Category | Lista, filtrat, faqezimi dhe harta |
| REP-08–09 | Report, ReportPhoto, User | Detajet dhe "Raportet e mia" |
| REP-10 | Category, Report | Menaxhimi i kategorive aktive |
