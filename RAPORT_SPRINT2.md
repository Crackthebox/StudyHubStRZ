# Raport Sprint 2 — StudyHub (18 noiembrie – 2 decembrie)

## 1. Obiectivele Sprint-ului
* **Containerizare și mediu de rulare (`[S2-1]`):** Configurarea mediului Docker (`Dockerfile`, `docker-compose.yml`, `.dockerignore`) pentru rularea izolată a aplicației ASP.NET Core 10 MVC împreună cu instanța SQL Server 2022 și aplicarea automată a migrațiilor la pornire.
* **Gestionarea materialelor de studiu și a conținutului multimedia (`[S2-2]`, `[S2-3]`):** Implementarea operațiilor CRUD pentru postări text, încărcarea imaginilor și a fișierelor video locale, integrarea link-urilor YouTube prin conversie automată în format `/embed/` și filtrarea postărilor după materie.
* **Grupuri de studiu și moderarea membrilor (`[S2-4]`, `[S2-5]`):** Implementarea creării și căutării grupurilor de studiu, a fluxului complet de cereri de înscriere (`Pending` / `Accepted`), precum și a acțiunilor de moderare (acceptare/respingere cereri, eliminare membri, părăsire grup și ștergere grup).
* **Documentare și retrospectivă (`[S2-6]`):** Actualizarea board-ului Trello pe tot parcursul sprint-ului, salvarea capturilor de început și final și redactarea concluziilor de retrospectivă.

---

## 2. Împărțirea task-urilor și statusul final

| ID Task | Denumire task | Responsabil | Status | Detalii implementare |
| :--- | :--- | :--- | :---: | :--- |
| **`[S2-1]`** | Configurare Docker și Docker Compose | Membru echipă | **DONE** | `Dockerfile`, `docker-compose.yml`, `.dockerignore`, `README.md`, migrare automată în `Program.cs`. |
| **`[S2-2]`** | Postări text (CRUD + filtrare materie) | Membru echipă | **DONE** | `PostsController.cs` + View-uri (`Index`, `Create`, `Edit`, `Details`, `Delete`), autorizare autor/Admin. |
| **`[S2-3]`** | Upload imagini/video și embed YouTube | Membru echipă | **DONE** | Salvare fișiere în `wwwroot/uploads/posts/` cu identificatori `Guid` și parser Regex pentru YouTube embed. |
| **`[S2-4]`** | Grupuri de studiu (CRUD + căutare + moderator) | Membru echipă | **DONE** | `StudyGroupsController.cs` + View-uri (`Index`, `Create`, `Details`, `Delete`), asignare automată `ModeratorId`. |
| **`[S2-5]`** | Cereri înscriere grup și gestionare membri | Membru echipă | **DONE** | Acțiuni `Join`, `AcceptRequest`, `RejectRequest`, `RemoveMember`, `Leave` bazate pe enum-ul `RequestStatus`. |
| **`[S2-6]`** | Documentare Sprint 2 și Retrospectivă | Membru echipă | **DONE** | Capturi Trello (început + final), actualizare raport și retrospectivă. |

---

## 3. Lista funcționalităților demonstrabile finalizate
1. **Rulare containerizată cu Docker Compose:** Pornirea simultană a serverului web (`http://localhost:8080`) și a bazei de date SQL Server printr-o singură comandă (`docker compose up --build`), cu popularea automată a rolurilor și a contului de administrator.
2. **Publicarea și administrarea materialelor de studiu:**
    * Vizualizarea feed-ului de materiale ordonat descrescător după data publicării și filtrarea după materie (accesibile și vizitatorilor neautentificați).
    * Crearea, editarea și ștergerea propriilor postări de către utilizatorii autentificați, cu suport pentru text, imagini (`.jpg`, `.png`, `.gif`, `.webp`), videoclipuri locale (`.mp4`, `.webm`, `.ogg`) și clipuri YouTube încorporate (`iframe`).
    * Validarea permisiunilor pe server astfel încât doar autorul postării să o poată edita, iar ștergerea să fie permisă exclusiv autorului sau unui `Admin`.
3. **Grupuri de studiu și fluxul de moderare:**
    * Crearea de grupuri de studiu pe materii, creatorul devenind automat moderator și membru activ (`RequestStatus.Accepted`).
    * Trimiterea cererilor de înscriere de către alți studenți autentificați (`RequestStatus.Pending`), cu prevenirea cererilor duplicate.
    * Panou dedicat moderatorului în pagina de detalii a grupului pentru aprobarea sau respingerea cererilor în așteptare, eliminarea membrilor activi și ștergerea grupului, precum și opțiunea membrilor de a părăsi grupul.

---

## 4. Capturi Trello (Început și Final Sprint 2)
* **Captură început Sprint 2 (18 noiembrie):** *(atașează aici imaginea de la începutul sprint-ului sau link-ul către fișierul din folderul `docs/`)*
* **Captură final Sprint 2 (2 decembrie):** *(atașează aici captura făcută acum cu toate cardurile `[S2-1]` – `[S2-6]` în coloana `DONE`)*

---

## 5. Funcționalități amânate pentru Sprint 3
* Sistemul de comentarii (`Comment`) și reacții (`PostReaction`: Like, Dislike, Helpful) la postările de studiu.
* Chat-ul / mesageria internă din paginile grupurilor de studiu (`GroupMessage`).
* Sistemul de urmărire între studenți (`UserFollow`) și filtrarea feed-ului după utilizatorii urmăriți.
* Panoul de administrare dedicat pentru moderarea globală a conținutului și a utilizatorilor.

---

## 6. Notițe de retrospectivă
* **Ce a mers bine:**
    * Definirea completă a modelelor Entity Framework Core și a relațiilor dintre ele încă de la începutul sprint-ului a permis implementarea rapidă a controllerelor și a interfețelor Razor.
    * Utilizarea enum-ului `RequestStatus` (`Pending`, `Accepted`) și a verificărilor stricte pe server (`Forbid()`) a simplificat gestionarea stărilor de apartenență în grupurile de studiu.
* **Ce poate fi îmbunătățit în Sprint 3:**
    * Integrarea mai frecventă a modificărilor prin Pull Request-uri mici în branch-ul `dev` pentru a evita conflictele sau duplicarea fișierelor între directoare.
    * Realizarea capturilor de ecran și a testării încrucișate imediat după finalizarea fiecărui card, înainte de termenul limită al sprint-ului.