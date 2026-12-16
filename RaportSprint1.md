# Raport Proiect – StudyHub

**Disciplina:** Dezvoltarea Aplicațiilor Web (ASP.NET Core 10 MVC)\
**Echipa:**

* **Membrul A:** \[Nume Prenume Membrul A\]
* **Membrul B:** \[Nume Prenume Membrul B\]

**Repository Git:** \[Link-ul către repository-ul vostru GitHub\]\
**Board Trello:** \[Link-ul către board-ul vostru Trello\]\
**Tehnologii utilizate:** ASP.NET Core 10 MVC, C#, Entity Framework Core, SQL Server (LocalDB), ASP.NET Core Identity, Bootstrap 5, jQuery Validation, Git / GitHub, Trello.

---

## 1. Descrierea Aplicației și Arhitectura Tehnică

**StudyHub** este o aplicație web colaborativă dedicată studenților, prin intermediul căreia aceștia își pot crea profiluri academice, se pot căuta între ei, pot forma grupuri de studiu moderate, pot partaja materiale educaționale (text, imagini, videoclipuri locale sau integrate YouTube), pot urmări alți colegi și pot primi feedback instant printr-un sistem de reacții și feed personalizat, beneficiind totodată de moderare automată a conținutului prin inteligență artificială.

### Arhitectura Software (MVC + Servicii)

Aplicația respectă șablonul arhitectural **Model-View-Controller (MVC)** din ASP.NET Core 10:

* **Models (`Models/`):** Entitățile de domeniu mapate în SQL Server prin Entity Framework Core (`ApplicationUser`, `StudyGroup`, `GroupMember`, `GroupMessage`, `Post`, `Comment`, `PostReaction`, `UserFollow`).
* **ViewModels (`ViewModels/`):** Clase dedicate transferului securizat de date între formulare și controllere (`EditProfileViewModel`, `ProfileDetailsViewModel`), prevenind vulnerabilitățile de tip *Over-Posting* (*Mass Assignment*) și separând regulile de validare ale interfeței de constrângerile bazei de date.
* **Data (`Data/`):** `ApplicationDbContext` (extinde `IdentityDbContext<ApplicationUser>`) pentru configurarea relațiilor prin Fluent API și `DbInitializer` pentru popularea automată a rolurilor și a datelor inițiale (*seeding*).
* **Controllers (`Controllers/`):** Gestionează cererile HTTP, aplică regulile de autorizare (`[Authorize]`, `[AllowAnonymous]`, verificare roluri) și coordonează interogările către baza de date.
* **Views (`Views/` & `Areas/Identity/`):** Pagini Razor stilizate cu Bootstrap 5, cu validare client-side activă prin `jquery.validate.unobtrusive.js`.

---

## 2. Planificarea Sprint 1 (10 – 17 Noiembrie) și Cerințele Selectate

În **Sprint 1**, echipa a stabilit arhitectura completă a bazei de date și a implementat funcționalitățile aferente primelor două cerințe din specificația proiectului:

1. **Cerința 1 – Tipuri de utilizatori și Sistemul de Autentificare:**
   * Configurarea proiectului ASP.NET Core 10 MVC cu SQL Server LocalDB și ASP.NET Core Identity.
   * Implementarea celor 3 tipuri de utilizatori:
     * **Vizitator neînregistrat:** acces la pagina principală, căutarea studenților și vizualizarea profilurilor publice (sau a informațiilor de bază pentru profilurile private).
     * **Utilizator înregistrat (Student):** rolul `"Student"` este atribuit automat la înregistrare; poate crea și edita propriul profil și poate accesa funcționalitățile autentificate.
     * **Administrator:** rolul `"Admin"` și contul implicit (`admin@studyhub.ro`) sunt create automat la pornirea aplicației prin `DbInitializer`.
2. **Fundația Bazei de Date (Entități & Migrări EF Core):**
   * Proiectarea diagramei Entitate-Relație pentru toate tabelele platformei.
   * Configurarea cheilor străine, a constrângerilor de unicitate și a regulilor de ștergere (`DeleteBehavior.Cascade` vs. `DeleteBehavior.Restrict`) în `ApplicationDbContext`.
3. **Cerința 2 – Căutare Studenți și Gestionarea Profilurilor:**
   * **Creare și editare profil:** formular complet cu validări client-side și server-side pentru nume complet, descriere, facultate, an de studiu (între `1` și `6`), upload local de imagine (`wwwroot/uploads/profiles/`) și setarea vizibilității (**Public** / **Privat**).
   * **Căutare studenți:** filtrare după nume întreg sau parțial (ex. căutarea `"Ion"` returnează `"Ionescu Maria"`), disponibilă inclusiv vizitatorilor neautentificați.
   * **Reguli de vizibilitate:** afișarea completă a profilului dacă `IsPublic == true` (sau dacă vizitatorul este proprietarul profilului, administrator ori urmăritor acceptat), respectiv afișarea exclusivă a numelui complet, descrierii și pozei de profil dacă `IsPublic == false`.

### Împărțirea Task-urilor în Sprint 1

| ID Card | Titlu Task | Modul / Cerință | Responsabil | Status |
| :--- | :--- | :--- | :--- | :--- |
| `[S1-1]` | Inițializare proiect MVC 10, Identity, 3 roluri, seed Admin & setup Git | Cerința 1 (Fundație) | Membrul A | Finalizat |
| `[S1-2]` | Proiectare diagramă ER, modele EF Core & migrări SQL Server | Fundație BD | Membrul B | Finalizat |
| `[S1-3]` | Creare și editare profil student + vizibilitate Public/Privat | Cerința 2 | Membrul A | Finalizat |
| `[S1-4]` | Căutare studenți (parțială/completă) și vizualizare profil | Cerința 2 | Membrul B | Finalizat |
| `[S1-5]` | Raport Etapa 1: Capturi Trello inițiale (TODO + board) și planificare | Documentație | Membrul B | Finalizat |

---

## 3. Capturi Board Trello (Sprint 1)

Pentru organizarea iterativă a dezvoltării, echipa utilizează un board Trello structurat pe coloanele `TODO / BACKLOG`, `IN PROGRESS`, `TESTING / REVIEW` și `DONE`.

### 3.1. Starea inițială (`TODO / BACKLOG` și începutul Sprint 1)

> **\[Inserează aici imaginea `Docs/Screenshots/trello-initial-backlog.png` – captura realizată înainte de mutarea cardurilor în DONE\]**

### 3.2. Starea la finalul Sprint 1

> **\[Inserează aici imaginea `Docs/Screenshots/trello-final-sprint1.png` – captura cu cardurile `[S1-1]` – `[S1-5]` finalizate și checklist-urile bifate\]**

---

## 4. Diagrama Entitate-Relație (Baza de Date)

> **\[Inserează aici imaginea `Docs/Screenshots/diagrama-bd.png`\]**

### Descrierea Entităților și a Deciziilor Arhitecturale

* **`ApplicationUser` (`AspNetUsers`):** Extinde `IdentityUser` cu câmpurile `FullName`, `Description`, `ProfileImageUrl`, `Faculty`, `StudyYear` (1–6) și `IsPublic`.
* **`StudyGroup`, `GroupMember`, `GroupMessage`:** Modelează grupurile de studiu, cererile de aderare (`Pending` / `Accepted`) și mesajele postate în grupuri.
* **`Post`, `Comment`, `PostReaction`:** Modelează materialele de studiu (text, imagini, videoclipuri locale sau YouTube embed), comentariile și reacțiile de tip „Util”.
* **`UserFollow`:** Relație unidirecțională *self-referencing many-to-many* pe `ApplicationUser` (`FollowerId` → `FollowedId`).
* **Constrângeri de integritate:**
  * Indecși unici compuși pe `(FollowerId, FollowedId)`, `(StudyGroupId, UserId)` și `(PostId, UserId)` pentru a preveni duplicatele la nivel de bază de date.
  * Utilizarea `DeleteBehavior.Restrict` pe legăturile secundare către `ApplicationUser` pentru a evita erorile SQL Server de tip *Multiple Cascade Paths*.

---

## 5. Planul Întâlnirilor și Jurnalul de Ședințe (Sprint 1)

| Data | Tip Întâlnire | Participanți | Obiective & Decizii Luate |
| :--- | :--- | :--- | :--- |
| **10 Noiembrie** | Sprint Planning & Kickoff | Membrul A, Membrul B | Configurarea repository-ului Git (`main`, `dev`, branch-uri `feature/...`), crearea board-ului Trello și împărțirea task-urilor pentru Sprint 1. Stabilirea schemei complete a bazei de date încă din prima săptămână pentru a preveni conflictele pe folderul `Migrations/`. |
| **13 Noiembrie** | Sincronizare Tehnică (Sync) | Membrul A, Membrul B | Integrarea `ApplicationUser` și a rolurilor (`Admin`, `Student`) cu cele 8 entități din `ApplicationDbContext`. Verificarea aplicării migrărilor pe ambele calculatoare și stabilirea convenției pentru upload-ul imaginilor în `wwwroot/uploads/profiles/`. |
| **17 Noiembrie** | Sprint Review & Integrare | Membrul A, Membrul B | Testare încrucișată (cross-testing) pe toate cele 3 roluri (Vizitator, Student, Admin): înregistrare, validări formular profil, upload poză, comutare Public/Privat, căutare parțială și restricții de afișare pe profilurile private. Merge final în `dev` și actualizarea board-ului Trello. |