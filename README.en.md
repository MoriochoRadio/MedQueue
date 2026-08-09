# MedQueue — Real-Time Queue Information Application for Large Hospitals

🇰🇷 [한국어](README.md) · 🇬🇧 English

> A mobile/desktop application that lets patients check their consultation queue number in real time without being tied to the waiting area in front of the exam room. An undergraduate team project carried out by a 5-person team in the 2024 Spring course *"Design and Project Fundamentals"* in the Department of Medical IT Engineering.

![Status](https://img.shields.io/badge/status-archived-lightgrey) ![Year](https://img.shields.io/badge/year-2024--1-blue) ![Platform](https://img.shields.io/badge/platform-Android%20%2B%20UWP-success) ![Stack](https://img.shields.io/badge/Xamarin.Forms-deprecated-orange) ![Backend](https://img.shields.io/badge/Firebase-Realtime%20DB-yellow)


> Exhibited at the 2024 Spring Department of Medical IT Engineering achievements exhibition

---

## ⚠ About the Build Status

This project was developed with **Xamarin.Forms** during the 2024 Spring semester. As of May 2024, official Microsoft support has ended (Xamarin.Forms was succeeded by .NET MAUI), so **it no longer builds in current Visual Studio environments.**

This repository is an **archive** of learning outcomes. Its purpose is to preserve and share the structure and decisions in the code itself, and the traces of my first hands-on attempts at real-time synchronization and multi-platform builds.

The Firebase credentials in the code (`<FIREBASE_AUTH_SECRET>`, `<ADMIN_PASSWORD>`, etc.) have all been replaced with learning dummies, and the original credentials have been revoked and invalidated from the Firebase console.

---

## 📚 Project Context

| Item | Details |
|---|---|
| **Period** | 2024 Spring semester (development completed: 2024-06-17) |
| **Affiliation** | Dept. of Medical IT Engineering, Konyang University |
| **Course** | Design and Project Fundamentals |
| **Advisor** | Song Ki-won |
| **Team name** | Daegi-UP ("Wait-UP", 5 members) |
| **Motif** | The Konyang University Hospital mobile application |
| **My (KimTaeKyoung) role** | **ENG1** — project design and implementation / application revision and management / system architecture and UML |
| **Deliverables I authored** | Requirements analysis (7p, sole author) + basic design document (14p, co-authored) + detailed design document (19p, co-authored) = **40p** |

---

## ❓ Problem Definition

> *"I waited an hour. The consultation was over in 3 minutes."*
> — Medifonews, 2014.01.16

![Problem](assets/screenshots/problem_long_wait.png)

As the concentration of patients at large hospitals intensifies, dissatisfaction with consultation waits has grown to the point where patients say *"one hour of waiting, three minutes of consultation."* Large hospitals partially support a *"queue notification text message"* service — but **because the constantly changing queue cannot be checked in real time**, patients end up waiting with their eyes glued to the monitor in front of the exam room.

*"Patients who cannot leave their seats for fear of missing their turn"* during a long wait — this spatial constraint is the problem our team set out to solve.

---

## 💡 Solution

![Solution](assets/screenshots/solution_overview.png)

> *"Provide real-time queue information anytime, anywhere, and free patients from the spatial constraint (in front of the monitor)."*

| Problem | Solution |
|---|---|
| Dependent on the monitor in front of the exam room | Real-time checking in a mobile app |
| Cannot leave the seat (spatial constraint) | Track your own queue number from anywhere |
| Unaware of the changing queue | Instant synchronization via Firebase Realtime DB |

---

## 🛠️ Tech Stack

**Language / Framework**
- C# + XAML
- **Xamarin.Forms 5.0.0** (simultaneous development of Android + UWP heads — multi-platform)

**Key libraries** (`LoginDesign3.csproj`)
- `Xamarin.Forms 5.0.0.2196`, `Xamarin.Essentials 1.7.0`, `Xamarin.Forms.PancakeView 2.3.0.759`
- `FirebaseDatabase.net 4.2.0`, `FireSharp 2.0.4`, `Plugin.FirebaseAuth 4.1.0`
- `Microsoft.UI.Xaml 2.4.3` (UWP), `AndroidSdk 0.9.0`

**Backend / Data**
- **Firebase Realtime Database** — real-time synchronization of patient/admin information and queue state

**Development tools**
- Visual Studio 2022

---

## 🤔 Why We Built It This Way — Technology Choice Q&A

**Q. Why C# (Xamarin.Forms)?**
We had to build both heads — patient mobile (Android) and desktop (UWP) — within a single semester, and Xamarin.Forms could build both platforms simultaneously from a single C# + XAML codebase. At the time (2024 Spring) it was still an officially supported stack, and the end of support (2024-05) coincided with the end of the semester.

**Q. Why Firebase Realtime DB?**
A queue is data that changes constantly, so we needed **real-time synchronization where changes are pushed to subscribers' screens immediately**, not a fetch-on-request model. We chose Firebase Realtime DB, which provides this without building a separate server, and the fact that it was a stack we had already handled in [the `022_FireBase` chapter of `study-windows-programming`](https://github.com/MoriochoRadio/study-windows-programming) was also an advantage within the semester schedule.

**Q. Why split into two actors, patient / admin?**
Because use-case analysis showed the two actors' needs differed — patients are *lookup-centric* (search, tracking their own number), admins are *management-centric* (registering and updating the queue). So we separated the two actors from the use-case diagram stage on, and designed the post-login main screen to branch automatically into admin/patient.

---

## 🏗️ System Design

### Use-case diagram

![Usecase Diagram](assets/architecture/usecase_diagram.png)

We designed with the two actors separated:

- **Patient**: user management service / patient information service / search service / queue management service / queue information service
- **Admin**: user management service / hospital information service / queue management service

User flows such as *"search → check queue information"* were made explicit with UML `include`/`extend` relationships.

### System architecture

![System Architecture](assets/architecture/system_architecture.png)

We organized Xamarin.Forms' cross-platform structure into 5 layers:

```
[ Applications ]    ← MedQueue (the part this project implemented directly)
[ Framework    ]    ← Xamarin.Forms + Firebase SDK
[ Library      ]    ← platform-common libraries
[ Runtime      ]    ← Android Runtime / .NET
[ OS           ]    ← Android / Windows 10 (UWP)
```

---

## ✨ Key Features

| # | Screen | Flow |
|---|---|---|
| 1 | Login / Sign-up | Patient number + password authentication → 6-step sign-up for new users |
| 2 | Main page | Screen branches automatically pre/post login (admin/patient/not logged in) |
| 3 | Profile edit · Search | Doctor search by department + direct entry into the queue |
| 4 | **Queue page** ⭐ | Own queue number highlighted + notification option + admin view |

### Screen scenarios

| | |
|---|---|
| **① Login · Sign-up** | **② Main (login branching)** |
| ![UI 1](assets/screenshots/ui_scenario_01_login.png) | ![UI 2](assets/screenshots/ui_scenario_02_main.png) |
| **③ Profile edit · Search** | **④ Queue (real-time sync)** |
| ![UI 3](assets/screenshots/ui_scenario_03_edit_search.png) | ![UI 4](assets/screenshots/ui_scenario_04_queue.png) |

---

## 👤 My Contribution (KimTaeKyoung · ENG1)

Since this was a team project, I clearly separate the parts I owned and wrote myself.

### 1) Deliverables authored — 40 pages

![Outputs Table](assets/screenshots/outputs_deliverables_table.png)


| # | Deliverable | Phase | Length | Notes |
|---|---|---|---|---|
| 6 | **Requirements analysis** | Analysis | 7p | Sole author |
| 11 | **Basic design document** | Design | 14p | Co-authored (with ◯◯◯) |
| 12 | **Detailed design document** | Design | 19p | Co-authored (with ◯◯◯) |

→ These 3 documents bundled into a single PDF: 📄 **[`docs/deliverables_authored_by_kim_taekyoung.pdf`](docs/deliverables_authored_by_kim_taekyoung.pdf)** (40p)

### 2) System architecture and UML

Exactly as specified in my role description on presentation slide 4 — I personally created the use-case diagram and the 5-layer architecture in the *System Design* section above.


---

## 📅 Project Schedule

![Gantt Chart](assets/gantt_chart.png)

Semester Gantt chart managed with MS Project. Final completion rate **100%** (per presentation slide 7).

---

## 🧪 Test Results

![Integration Test](assets/screenshots/result_integration_test.png)

Integration testing of 6 pages (login / sign-up / main / profile edit / search / queue) — no issues found overall.

---

## 🔭 Future Development Plans (as presented at the time)

![Future Plans](assets/screenshots/retrospective_future_plans.png)

Next steps proposed on presentation slide 23:

- Integrate this feature into the **Konyang University Hospital app**, which served as the motif
- **Push notifications** — receive queue status without launching the app
- **Build the admin queue page as a website** — currently only the mobile/UWP heads exist

> These plans were not implemented as the semester ended, and with the end of Xamarin.Forms support they will not be continued directly on this codebase. However, the thinking behind *"real-time sync + notifications + multi-device"* carried on into later projects (see the retrospective below).

---

## ✍️ Code

The code in this repo is not a *polished final product* — it is the trail left by *an undergraduate sophomore touching mobile/Firebase for the first time*. Things deliberately left unpolished during cleanup:

### Comments with English typos preserved as is

```csharp
// MainPage.xaml.cs L37
frameOpt.IsVisible = false;   //// Fix --> changed from Ture to False
//                                          ↑ typo for True

// Search.xaml.cs L96
// Method that runs on the Picker's SelectecIndexChanged event
//                ↑ typo for SelectedIndexChanged
```

`Ture`, `Selectec` — traces of an undergraduate honestly learning a technology handled for the first time within one semester. Rather than polishing only the result to perfection, I preserved them because they are **a record of self-learning that is meaningful in itself**.

### Korean comments spelling out "what does this code do"

```csharp
// Search.xaml.cs L102
// When the SearchBar and Picker events fire,
// the method that updates the ListView according to the event's conditions

// JoinPage.xaml.cs L52~55
// After handling the sign-up and so on,
// navigate to the login page
// Remove the current page (sign-up page) from the stack

// Queue.xaml.cs L87
// Select the patient whose patient number matches the logged-in user's
```

Traces of me learning by explaining to myself *"what is this code doing"* (comments translated to English above).

---

## 📂 Archive

| Material | Path | Length |
|---|---|---|
| 📄 Deliverables I authored (requirements · basic design · detailed design) | [`docs/deliverables_authored_by_kim_taekyoung.pdf`](docs/deliverables_authored_by_kim_taekyoung.pdf) | 40p |
| 📄 Consolidated full deliverables (teammate PII masked) | [`docs/deliverables_full_redacted.pdf`](docs/deliverables_full_redacted.pdf) | 164p |
| 🎤 Final presentation | [`docs/presentation_final_redacted.pptx`](docs/presentation_final_redacted.pptx) | 29 slides |
| 🎯 Achievements exhibition panel | [`docs/exhibition_panel_redacted.pptx`](docs/exhibition_panel_redacted.pptx) | 1 slide |
| 📝 Revision history memo | [`docs/revision_history.docx`](docs/revision_history.docx) | — |

> On slides 1, 4, and 26 of the presentation and slide 1 of the panel, the names of the 4 teammates other than me are masked as `◯◯◯`. My own name (Kim TaeKyoung) and GitHub URL were left as is.

---

## 📚 References (articles cited at the time)

- Bae Jun-yeol, *"How much wait time is left?" — check it with a smartphone app*, Medifonews, 2014.01.16
- Choi Su-sang, *University hospitals enter emergency mode — patient decline raises fears of outpatient care paralysis*, The Financial News, 2024.03.10

---

## ✍️ Retrospective

This was my first attempt at addressing a real inconvenience in the medical field — the long wait times at large hospitals — by *"freeing patients from being tied to the space in front of the exam room."* In the process:

- **Real-time synchronization with Firebase Realtime DB** — what had only been student-info CRUD at the learning stage in [the `022_FireBase` chapter of `study-windows-programming`](https://github.com/MoriochoRadio/study-windows-programming) expanded in this project into *"a screen where the queue state changes in real time."*
- **Multi-platform builds with Xamarin.Forms** — my first hands-on experience developing two heads, Android and UWP, simultaneously from the same code.
- **My role within team collaboration** — as ENG1 in a 5-person team (PM/CM/QA/ENG×2), I was responsible for authoring 40 pages of deliverables (requirements and design documents) and creating the system architecture and UML. The five `////수정` ("fix") markers in the code and the memos in `수정 내역.docx` (revision history) are truthful traces of *"code that was not finished in one pass."*

This experience carried on into later projects:

- [`ElderCaringApp`](https://github.com/MoriochoRadio/ElderCaringApp) — the *"patient card + real-time monitoring"* UX expanded into *"a guardian monitoring a senior's condition"*
- [`SchoolbusRFID`](https://github.com/MoriochoRadio/SchoolbusRFID) — the real-time location/status display UI pattern
- [`AI_Lung_1`](https://github.com/MoriochoRadio/AI_Lung_1), `sperm-ai`, `seed-project` — the starting point of *"solving medical problems directly"* expanded into *"medical + AI"*

Xamarin.Forms itself reached end of official support in May 2024, making this repo an archive that no longer builds — but **the medical-domain mindset learned here — *"solve a patient's real inconvenience with code"* — became the foundation of every project that followed.**

---

## 🗂️ Related Repositories

### The foundational learning that made this project possible
- [`study-windows-programming`](https://github.com/MoriochoRadio/study-windows-programming) — `022_FireBase`, `025_SensorMonitering`, `033_Mysql` chapters
- [`study-java`](https://github.com/MoriochoRadio/study-java) — OOP · interfaces
- [`study-algorithms`](https://github.com/MoriochoRadio/study-algorithms) — data structures

### The next steps this project led to
- [`ElderCaringApp`](https://github.com/MoriochoRadio/ElderCaringApp) — elder care monitoring
- [`SchoolbusRFID`](https://github.com/MoriochoRadio/SchoolbusRFID) — student safety RFID
- [`AI_Lung_1`](https://github.com/MoriochoRadio/AI_Lung_1) — lung medical imaging AI
- [`seed-project`](https://github.com/MoriochoRadio/seed-project) — capstone (in progress)

---

## License

See [`LICENSE.md`](LICENSE.md). This repository publishes the learning outcomes of an undergraduate team project for portfolio purposes; commercial use requires team agreement.

---

*Author: [MoriochoRadio](https://github.com/MoriochoRadio) (KimTaeKyoung) · Dept. of Medical IT Engineering, Konyang University*
