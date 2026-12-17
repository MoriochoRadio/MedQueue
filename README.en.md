<img src="docs/readme/banner_en.png" width="100%" alt="MedQueue — hospital queue app. Live queue position, expected wait time, Excellence Award at the 2024 Spring design course exhibition">

<div align="center">

![C#](https://img.shields.io/badge/C%23-512BD4?logo=dotnet&logoColor=white) ![Xamarin.Forms](https://img.shields.io/badge/Xamarin.Forms-5.0-3498DB?logo=xamarin&logoColor=white) ![Firebase](https://img.shields.io/badge/Firebase-Realtime_DB-DD2C00?logo=firebase&logoColor=white) ![Android](https://img.shields.io/badge/Android-34A853?logo=android&logoColor=white) ![Award](https://img.shields.io/badge/Exhibition-Excellence_Award_(2024--1)-1A5FB4)

[한국어](README.md) | **English**

</div>

> [!IMPORTANT]
> An undergraduate course team project. This repository keeps the code as it was when finished in June 2024, and it is a learning prototype, not a service connected to a hospital system.

## At a glance

<table>
<tr><th width="130" align="left">Intent</th><td>Instead of waiting for your name to appear on the screen by the exam room, check your place in line on your phone in real time</td></tr>
<tr><th align="left">Period · Team</th><td>Mar 4 – Jun 21, 2024 (15 weeks) · team of 5 · Konyang University, Dept. of Medical IT Engineering, Design and Project Basics I</td></tr>
<tr><th align="left">Stack</th><td>C# · Xamarin.Forms · Firebase Realtime Database</td></tr>
<tr><th align="left">My role</th><td><b>ENG — queue position · expected wait calculation (C#) · Firebase Realtime DB sync · co-design of the DB structure · requirements analysis · UML</b></td></tr>
<tr><th align="left">Key results</th><td>Completed, in 15 weeks, an app where <b>the position and expected wait on the patient's phone change as soon as the admin changes the queue</b><br><b>Excellence Award at the design course exhibition</b> (2024 Spring)</td></tr>
</table>

<p align="center">
<a href="#1-why-we-built-it">Why we built it</a> ·
<a href="#2-what-it-does">What it does</a> ·
<a href="#3-how-we-built-it">How we built it</a> ·
<a href="#4-results-and-limits">Results and limits</a> ·
<a href="#5-review">Review</a> ·
<a href="#code-and-running-it">Code and running it</a>
</p>

## 1. Why we built it

In a large hospital it is hard to leave your seat until your name shows up on the screen by the exam room. You never know when you will be called, so even a quick trip to the shop feels risky.

| Problem | Today | This project |
|---|---|---|
| **Where&nbsp;you&nbsp;wait** | You have to stay where you can see the screen by the exam room | Check the queue from anywhere on your phone |
| **Queue&nbsp;changes** | The queue-order text messages some hospitals send do not show the changing queue | The app screen updates as soon as the queue changes |
| **Time&nbsp;left** | No way to know how much longer you will wait | Calculates and shows the expected wait from your position |

## 2. What it does

The patient logs in, finds the doctor, and sees their place in that doctor's queue; the admin manages the queue.

<img src="docs/readme/flow_en.png" width="100%" alt="Four app screens. Patient screens: 1 Log in (ID and password), 2 Sign up (register patient details), 3 My position (my turn highlighted and expected wait). Admin screen: 4 Manage queue (add patients and set minutes per patient)">

| User | What they can do |
|---|---|
| **Patient** | Search by department · doctor → see my position and expected wait in the queue → choose at which position to be alerted |
| **Admin** | Add · remove patients in the queue, enter minutes per patient, post notices |

## 3. How we built it

There is no separate server; the app reads and writes the Firebase Realtime Database directly. In the flow from the value the admin enters to the patient's screen, my part is shown below.

```mermaid
flowchart LR
    AD[Admin screen<br/>add patient · set minutes] --> DB[(Firebase Realtime DB<br/>department › doctor › queue)]
    DB --> SY[Real-time sync<br/>the app receives changes at once]
    SY --> CA[Find my position<br/>calculate expected wait]
    CA --> UI[Patient screen<br/>highlight my turn · alert]
    classDef mine fill:#FFFFFF,stroke:#C8322B,stroke-width:3px,color:#C8322B
    classDef shared fill:#FFFFFF,stroke:#C8322B,stroke-width:2px,stroke-dasharray:5 3,color:#2B3038
    classDef plain fill:#FFFFFF,stroke:#9AA0A8,stroke-width:1px,color:#2B3038
    class SY,CA mine
    class DB shared
    class AD,UI plain
```

<p align="center"><sub>Thick red border = my part · dashed red = designed together with the other developer · gray = screens (design by a teammate)</sub></p>

**What I did**

- **Queue position · expected wait** — In C#, found the logged-in patient's place in the queue, highlighted it, and showed the expected wait as my position times the minutes per patient.
- **Firebase Realtime DB sync** — Connected the app so that when the queue · minutes · notice values change, it receives them at once and redraws the screen. I designed the DB structure (department › doctor › queue) together with the other developer.
- **Requirements analysis · UML** — Wrote the requirements analysis (7 pages) and drew the use case diagram and the 5-layer architecture diagram in StarUML. I co-wrote the basic · detailed design documents (33 pages) with the other developer.

<img src="docs/readme/wait_time_en.png" width="100%" alt="Left: the queue on the patient screen. Of four people, my turn (3rd) is highlighted in orange. Top right, the formula: my position 3rd times 5 minutes per patient equals an expected wait of 15 minutes. Below, three steps. 1 Admin adds a patient to the queue and the value in Firebase Realtime DB changes. 2 The patient app receives the change and the position updates without refreshing. 3 In-app alert as my turn nears">

<p align="center"><sub>Expected wait — my position times the minutes per patient.</sub></p>

<table>
<tr><th width="90" align="left">Situation</th><td>Only during development did we notice that features users clearly need, such as an ID duplicate check and password recovery, were missing from the requirements.</td></tr>
<tr><th align="left">Action</th><td>I rewrote the requirements analysis with the missing features and revised the design documents to match.</td></tr>
<tr><th align="left">Result</th><td>Both features went into the sign-up · log-in screens. I learned that <b>requirements must be written down completely, from the user's side, before development starts</b>.</td></tr>
</table>

## 4. Results and limits

| Item | Result |
|---|---|
| App | **Completed as an Android app**, from log-in · sign-up · search to the queue screens (patient · admin) |
| Live position | When the admin changes the queue, **the position and expected wait on the patient screen change at once** |
| Testing | Integration test of 6 screens · 41 items, **no issues** (final presentation slides) |
| Award | **Excellence Award**, 2024 Spring design course exhibition |
| Documents | Deliverables 164 pages (40 of them written by me) · 29 presentation slides |

> [!WARNING]
> **Limits** — The expected wait is not a measured consultation time; it is the minutes per patient entered by the admin multiplied by the position. Alerts appear only while the app is open; push notifications that arrive with the app closed were not built. The queue is also entered by hand by the admin, not taken from the hospital's registration system.

## 5. Review

As the first app I built, to solve the inconvenience of waiting on a health check-up day, it made me want to become **a developer who helps the people who come to hospitals**.

**If I did it again**, I would start development only after listing, from the user's side, the basic features such as log-in.

## Code and running it

| Location | Contents |
|---|---|
| [`src/LoginDesign3/`](src/LoginDesign3/) | Shared app code (C# · XAML) — the queue is in `Userqueue.xaml.cs` (patient) · `Queue.xaml.cs` (admin) |
| [`src/LoginDesign3.Android/`](src/LoginDesign3.Android/) | Android app project |
| [`src/LoginDesign3.UWP/`](src/LoginDesign3.UWP/) | Windows (UWP) app project |

This is the code as of June 2024, with the Firebase key replaced by a placeholder. Official support for Xamarin.Forms ended in May 2024, and I have not checked whether it builds in a current environment.

## More

| Document | Contents |
|---|---|
| [Full&nbsp;project&nbsp;notes](docs/project-notes.en.md) | The entire previous README (problem definition · technology Q&A · system design · schedule · test results · retrospective) |
| [Deliverables&nbsp;I&nbsp;wrote](docs/deliverables_authored_by_kim_taekyoung.pdf) | Requirements analysis · basic design · detailed design (40 pages, in Korean) |
| [All&nbsp;deliverables](docs/deliverables_full_redacted.pdf) · [Slides](docs/presentation_final_redacted.pptx) | Deliverables 164 pages · 29 slides (in Korean) |
| [Exhibition&nbsp;panel](docs/exhibition_panel_redacted.pptx) | The 1-page panel shown at the exhibition (in Korean) |

## Team

| Role | Work |
|---|---|
| **ENG Taekyoung Kim** | **Queue position · expected wait calculation, Firebase Realtime DB sync, requirements analysis · UML** |
| 4 teammates (PM · CM · QA · ENG) | Schedule management, documents · configuration management, testing · demo video, screen design |
| Together | Firebase DB structure design, basic · detailed design documents |
