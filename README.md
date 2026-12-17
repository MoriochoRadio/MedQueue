<img src="docs/readme/banner.png" width="100%" alt="MedQueue — 병원 대기 순번 앱. 순번 실시간 확인, 예상 대기 시간 계산, 2024-1 설계교과목 성과전시회 우수상">

<div align="center">

![C#](https://img.shields.io/badge/C%23-512BD4?logo=dotnet&logoColor=white) ![Xamarin.Forms](https://img.shields.io/badge/Xamarin.Forms-5.0-3498DB?logo=xamarin&logoColor=white) ![Firebase](https://img.shields.io/badge/Firebase-Realtime_DB-DD2C00?logo=firebase&logoColor=white) ![Android](https://img.shields.io/badge/Android-34A853?logo=android&logoColor=white) ![Award](https://img.shields.io/badge/성과전시회-우수상_(2024--1)-1A5FB4)

**한국어** | [English](README.en.md)

</div>

> [!IMPORTANT]
> 학부 수업 팀 프로젝트입니다. 2024년 6월 완성 시점의 코드를 그대로 보관한 저장소이고, 병원 시스템과 연결한 서비스가 아니라 학습용 시제품입니다.

## 한눈에 보기

<table>
<tr><th width="110" align="left">기획 의도</th><td>진료실 앞 모니터에 내 이름이 뜨기만 기다리지 않고, 휴대폰으로 순번을 실시간 확인하게 하자</td></tr>
<tr><th align="left">기간 · 인원</th><td>2024.03.04 ~ 06.21 (15주) · 5인 팀 · 건양대학교 의료IT공학과 설계및프로젝트기본Ⅰ</td></tr>
<tr><th align="left">기술</th><td>C# · Xamarin.Forms · Firebase Realtime Database</td></tr>
<tr><th align="left">내 역할</th><td><b>ENG — 대기 순번 · 예상 대기 시간 계산(C#) · Firebase 실시간 DB 연동 · DB 구조 공동 설계 · 요구사항 분석서 · UML 작성</b></td></tr>
<tr><th align="left">주요 결과</th><td>관리자가 대기열을 바꾸면 <b>환자 휴대폰의 순번과 예상 대기 시간이 바로 바뀌는 앱</b>을 15주에 완성<br><b>설계교과목 성과전시회 우수상</b> (2024-1)</td></tr>
</table>

<p align="center">
<a href="#1-왜-만들었나">왜 만들었나</a> ·
<a href="#2-무엇을-하나">무엇을 하나</a> ·
<a href="#3-어떻게-만들었나">어떻게 만들었나</a> ·
<a href="#4-결과와-한계">결과와 한계</a> ·
<a href="#5-리뷰">리뷰</a> ·
<a href="#코드와-실행">코드와 실행</a>
</p>

## 1. 왜 만들었나

큰 병원에서는 진료실 앞 모니터에 이름이 뜰 때까지 자리를 떠나기 어렵습니다. 언제 불릴지 몰라, 잠깐 매점에 다녀오는 것도 순서를 놓칠까 불안합니다.

| 문제 | 지금은 | 이 프로젝트는 |
|---|---|---|
| **기다리는&nbsp;곳** | 진료실 앞 모니터가 보이는 자리를 지켜야 함 | 휴대폰으로 어디서든 대기열을 확인 |
| **순번&nbsp;변화** | 일부 병원의 대기 순서 알림 문자로는 바뀌는 대기열을 볼 수 없음 | 대기열이 바뀌면 앱 화면에 바로 반영 |
| **남은&nbsp;시간** | 얼마나 더 기다릴지 알 수 없음 | 내 순번으로 예상 대기 시간을 계산해 표시 |

## 2. 무엇을 하나

환자는 로그인한 뒤 진료의를 찾아 대기열에서 내 순번을 보고, 관리자는 그 대기열을 관리합니다.

<img src="docs/readme/flow.png" width="100%" alt="앱 화면 네 장. 환자가 쓰는 화면은 1 로그인(아이디와 비밀번호), 2 회원가입(처음이면 환자 정보 등록), 3 내 순번 확인(내 차례 강조와 예상 대기 시간). 관리자가 쓰는 화면은 4 대기열 관리(환자 추가와 진료 시간 입력)">

| 쓰는 사람 | 할 수 있는 일 |
|---|---|
| **환자** | 진료과 · 진료의 검색 → 대기열에서 내 순번과 예상 대기 시간 확인 → 몇 번째가 되면 알릴지 설정 |
| **관리자** | 대기열에 환자 추가 · 삭제, 환자 1명당 진료 시간 입력, 공지사항 등록 |

## 3. 어떻게 만들었나

따로 서버를 두지 않고, 앱이 Firebase 실시간 DB를 바로 읽고 씁니다. 관리자가 넣은 값이 환자 화면에 닿기까지의 흐름에서 내가 맡은 부분은 아래와 같습니다.

```mermaid
flowchart LR
    AD[관리자 화면<br/>환자 추가 · 진료 시간 입력] --> DB[(Firebase 실시간 DB<br/>진료과 › 진료의 › 대기열)]
    DB --> SY[실시간 연동<br/>값이 바뀌면 앱이 바로 받음]
    SY --> CA[내 순번 찾기<br/>예상 대기 시간 계산]
    CA --> UI[환자 화면<br/>내 차례 강조 · 알림]
    classDef mine fill:#FFFFFF,stroke:#C8322B,stroke-width:3px,color:#C8322B
    classDef shared fill:#FFFFFF,stroke:#C8322B,stroke-width:2px,stroke-dasharray:5 3,color:#2B3038
    classDef plain fill:#FFFFFF,stroke:#9AA0A8,stroke-width:1px,color:#2B3038
    class SY,CA mine
    class DB shared
    class AD,UI plain
```

<p align="center"><sub>빨간 굵은 테두리 = 내가 맡은 부분 · 빨간 점선 = 다른 개발 담당과 함께 설계한 부분 · 회색 = 화면 (디자인은 팀원)</sub></p>

**내가 한 일**

- **대기 순번 · 예상 대기 시간 계산** — 대기열에서 로그인한 환자의 자리를 찾아 강조하고, 내 순번에 환자 1명당 진료 시간을 곱해 예상 대기 시간을 보여 주도록 C#으로 짰습니다.
- **Firebase 실시간 DB 연동** — 대기열 · 진료 시간 · 공지사항 값이 바뀌면 앱이 바로 받아 화면을 다시 그리도록 연결했습니다. DB 구조(진료과 › 진료의 › 대기열)는 다른 개발 담당과 함께 설계했습니다.
- **요구사항 분석서 · UML** — 요구사항 분석서(7쪽)를 쓰고, StarUML로 유스케이스 다이어그램과 5계층 아키텍처 다이어그램을 그렸습니다. 기본 · 상세 설계서(33쪽)는 다른 개발 담당과 함께 썼습니다.

<img src="docs/readme/wait_time.png" width="100%" alt="왼쪽은 환자 화면의 대기열. 네 명 중 세 번째인 내 차례가 주황색으로 강조되어 있다. 오른쪽 위는 계산식: 내 순번 3번째 곱하기 1명당 진료 시간 5분은 예상 대기 시간 15분. 아래는 세 단계. 1 관리자가 환자를 대기열에 추가하면 Firebase 실시간 DB의 값이 바뀜. 2 환자 앱이 바뀐 대기열을 바로 받아 새로 고치지 않아도 순번이 바뀜. 3 내 차례가 가까워지면 앱 안에서 알림">

<p align="center"><sub>예상 대기 시간 — 내 순번에 환자 1명당 진료 시간을 곱합니다.</sub></p>

<table>
<tr><th width="70" align="left">상황</th><td>개발 도중에야 아이디 중복 확인이나 비밀번호 찾기처럼 사용자에게 꼭 필요한 기능이 요구사항에 빠진 것을 알았습니다.</td></tr>
<tr><th align="left">한 일</th><td>빠진 기능을 넣어 요구사항 분석서를 다시 쓰고, 설계서도 그에 맞춰 고쳤습니다.</td></tr>
<tr><th align="left">결과</th><td>두 기능이 회원가입 · 로그인 화면에 들어갔습니다. <b>개발 전에 요구사항을 사용자 입장에서 빠짐없이 적어 두어야 한다</b>는 것을 배웠습니다.</td></tr>
</table>

## 4. 결과와 한계

| 항목 | 결과 |
|---|---|
| 앱 | 로그인 · 회원가입 · 검색 · 대기열(환자 · 관리자) 화면까지 **Android 앱으로 완성** |
| 실시간 순번 | 관리자가 대기열을 바꾸면 환자 화면의 **순번과 예상 대기 시간이 바로 바뀜** |
| 시험 | 통합 시험 6개 화면 · 41개 항목 **이상 없음** (최종 발표 자료) |
| 수상 | 2024-1 설계교과목 성과전시회 **우수상** |
| 문서 | 산출물 164쪽 (그중 내가 쓴 것 40쪽) · 발표 자료 29장 |

> [!WARNING]
> **한계** — 예상 대기 시간은 실제 진료 시간을 잰 값이 아니라, 관리자가 넣은 1명당 시간에 순번을 곱한 값입니다. 알림은 앱을 켜 둔 동안에만 뜨고, 앱을 꺼 두어도 오는 푸시 알림은 만들지 못했습니다. 대기열도 병원 접수 시스템에서 오는 것이 아니라 관리자가 손으로 넣습니다.

## 5. 리뷰

건강검진 날 기다린 불편을 풀려고 만든 첫 앱으로, **병원을 찾는 사람들을 돕는 개발자가 되겠다**는 마음이 생겼습니다.

**다시 한다면** 로그인 같은 기본 기능부터 사용자 입장에서 목록을 만들고 개발을 시작하겠습니다.

## 코드와 실행

| 위치 | 내용 |
|---|---|
| [`src/LoginDesign3/`](src/LoginDesign3/) | 앱 공통 코드 (C# · XAML) — 대기열은 `Userqueue.xaml.cs`(환자) · `Queue.xaml.cs`(관리자) |
| [`src/LoginDesign3.Android/`](src/LoginDesign3.Android/) | Android 실행 프로젝트 |
| [`src/LoginDesign3.UWP/`](src/LoginDesign3.UWP/) | Windows(UWP) 실행 프로젝트 |

2024년 6월 완성 시점의 코드이고, Firebase 키는 자리표시자로 바꿔 두었습니다. Xamarin.Forms는 2024년 5월에 공식 지원이 끝나, 지금 환경에서 빌드되는지는 확인하지 못했습니다.

## 더 보기

| 문서 | 내용 |
|---|---|
| [프로젝트&nbsp;기록&nbsp;전체](docs/프로젝트_기록.md) | 이전 README 전체 (문제 정의 · 기술 선택 Q&A · 시스템 설계 · 일정 · 시험 결과 · 회고) |
| [내가&nbsp;쓴&nbsp;산출물](docs/deliverables_authored_by_kim_taekyoung.pdf) | 요구사항 분석서 · 기본 설계서 · 상세 설계서 (40쪽) |
| [전체&nbsp;산출물](docs/deliverables_full_redacted.pdf) · [발표&nbsp;자료](docs/presentation_final_redacted.pptx) | 산출물 164쪽 · 발표 29장 |
| [성과전시회&nbsp;판넬](docs/exhibition_panel_redacted.pptx) | 전시회에 낸 판넬 1장 |

## 팀

| 역할 | 맡은 일 |
|---|---|
| **ENG 김태경** | **대기 순번 · 예상 대기 시간 계산, Firebase 실시간 DB 연동, 요구사항 분석서 · UML 작성** |
| 팀원 4명 (PM · CM · QA · ENG) | 일정 관리, 문서 · 형상 관리, 시험 · 시연 영상, 화면 디자인 |
| 함께 | Firebase DB 구조 설계, 기본 · 상세 설계서 |
