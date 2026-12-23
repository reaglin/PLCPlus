# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.
The portfolio's shared guidance is in `..\CLAUDE.md` (loaded automatically).

## What this is

**PLC+** (repo `PLCPlus`, public at https://github.com/reaglin/PLCPlus; free on the Microsoft Store, name reserved by Ron 2026-11-04) teaches PLC programming at home, from electrical and logic basics to advanced ladder logic,
with **simulated machines in place of real hardware**. It is the self-paced half of a PLC course; the lab is the other half.
It is for students, faculty in a grant training cohort, and the instructors who receive learners' progress reports.
WPF on .NET 10. The source is Ron's specification, `docs/SPECIFICATION.pdf` (2026-11-04).

**Status: phase 0 built 2026-11-04** (⚠️ Ron's hand-test 0). Built so far:
- the engine: the program model, the scan cycle on a simulated clock, the IEC instruction set, forcing, faults and the
  validator;
- the grader;
- the first scene and challenge (motor start/stop);
- a first-look window.

**Phase 1 (the engine) built 2026-11-04:** arrays and structures, breakpoints, traces, failure replay, and the reference
programs R01–R11 with their traces (`tests/golden/`) and the Allen-Bradley lab guide (`docs/LAB-COMPARISON.md`). 101 tests
pass (130 since phase 2). Ron answered all 14 plan questions on 2026-11-04 (`docs/PLAN.md` D10–D19). **Phase 2 (scenes) built 2026-11-04:** six machines (pilot lights, motor, traffic light,
garage door, tank, conveyor sorter), each with a challenge, a working program and a common mistake; the window is now a
preview for the PLC instructors' review (`docs/INSTRUCTOR-REVIEW.md`). The Allen-Bradley comparison waits for the lab
instructor. **Phase 3 (the ladder editor) built 2026-11-04:** `src/Plc.Editors` holds the editing (tested
without a window); "My program (edit it)" in the preview is editable, runs live, and is kept per challenge. **Phase 4 (the
learning path) built 2026-11-04:** the window is now the family's tree-and-tabs layout: 12 modules, each a list of items, each
item with Learn / Example / Exercise / Reference tabs (Ron, D20); content as Markdown with front-matter
(`docs/CONTENT-FORMAT.md`), the validator `tools/ContentValidator`, and progress for one learner. **Phase 5 (assessment) built 2026-11-04:**
timing windows and ordering in tests, Replay the failed test, attempts with hints and computer, questions of five kinds on the module
checks (find the fault on a faulted machine), mastery per outcome. The instructors review on https://softwareplus.ai/plcplus/review/.
**Phase 6 (learners and progress files) built 2026-11-05:** the start screen "Who is learning?", PIN-locked
`.plcprogress` files in `%ProgramData%\PLCPlus\Learners` (`Learning.Core.Learners`), recovery code, wrong-PIN waits, auto-lock,
import and merge, required backups with reminders, the event log; My program and answers per learner.
**Phase 7 (the dashboard) built 2026-11-05:** My progress at the top of the tree (path map ★ ✓ ↺ ◐ ○, module checks as submission
points, review suggested, outcomes), totals and time on task above the tree, View ▸ text size per learner, Help on the web and Check
for a new version; MVVM step 1 (CommunityToolkit.Mvvm; `src/Learning.Shell/ViewModels/ShellViewModel.cs` holds the window's state).
**Phase 8 (reports) built 2026-11-05:** Hand in a report (now in PlusBook Tools at the top of the path): a signed, tagged PDF/A progress report per module
check or of everything (`Learning.Core.Reports` makes the snapshot, the seal, the result line `PLC1|…` and the check;
`src/Learning.Reports.Pdf` draws it with PDFsharp and QRCoder), My details for reports, Send to my instructor, the reports made, and
File ▸ Check a report (for instructors) with class codes (D23). `PLCPLUS_SAVE_TO=<folder>` saves reports there without the Save
dialog (captures only).
**Phase 9 (the content for Units 1–5) first drafts 2026-11-05:** modules 1, 2 and 4 written (lessons, practice questions on every
item, a check each), modules 3 and 5 revised; a typed-answer question kind (`text`: binary, hex, BCD); five example machines so every
Example tab runs a machine **like** its exercise's (D21; `tools/make-example-machines.py`; the motor can now run in reverse); the
outcomes in `docs/OUTCOMES.md` (`tools/make-outcomes.py`) for Ron to review. 277 tests.
**Phase 10 (modules 6, 7, 8 and 11) first drafts 2026-11-05:** timers and counters (TONR added), data and math (thumbwheel and
numeric display components), sequencing (cylinder component, step logic, step numbers, state machines, SFC introduced), troubleshooting
(`Tag:failed` device faults, find-and-fix exercises with a challenge's `startProgram`); 50 items, 40 machines. **Pop out** (Ron): the
Example or Exercise in its own resizable modal window. The validator enforces D21 (no Example or picture shows an exercise's answer).
374 tests.
**Phase 11 (the release gate) built 2026-11-05:** a full UX sweep of every screen fixed; "preview" gone (title PLC+, version 1.0.0 in
`Directory.Build.props`); Help ▸ Testing guide and feedback, and the start screen's part for instructors; the round manual test at the
top of `docs/MANUAL-TESTING.md`. 375 tests.
**Phase 12 (the Store) built 2026-11-05:** the icon (a ladder rung, the amber "+" as its coil), the MSIX scripts from Author+
(`packaging/`), the release documents (`docs/release/STORE-SUBMISSION.md`, `LAB-INSTALL.md`), screenshots (`store/`), About's Store
line (shown once `StoreUpdates.StorePage` has the Store ID), and on softwareplus.ai the privacy policy, the instructors' testing guide
(`/plcplus/testing/`) and the review site without the zip. ⚠️ Waits for Ron: the Package/Identity/Name and Store ID from Partner
Center, WACK, then the submission (hidden, direct link).

**The window's room (plan W.1–W.7) and Help ▸ Send feedback (F.1) built 2026-11-23** for the next release, from PythonProgramming+ and
WebDevelopment+: PlusBook Tools first in the path, the PlusBook Learning block under it folding down, Collapse Menu, help hiding to the
right with a light blue strip, the start screen in coloured sections with About PlusBooks and Send feedback, "In development" for modules
9, 10 and 12, on **Learning Core 1.10.2**; window tests in `tests/Learning.Shell.Tests`; 373 tests. F.3 (the privacy page) is live.
**Store update 1.1.0 prepared 2026-11-23** (plan 12.12; 1.0.0.0 is live, hidden; 1.0.1 was never submitted and is superseded):
`artifacts\store\PLCPlus_1.1.0.0_x64_bundle.msixupload` with the real identity, nine new screenshots, the listing and testers' notes in
`docs/release/STORE-SUBMISSION.md`, softwareplus.ai/plcplus deployed. WACK PASS 23/24; submitted 2026-11-23; **live on the Microsoft Store 2026-11-24** (tagged `v1.1.0`).
**The readiness round, 2026-12-01** (Ron's D1–D10 in `..\PLUSBOOK-READINESS.md`; plan "The readiness round — 1.2.0"): the next version is
**1.2.0**, on **Learning Core 1.40.0** with `Eaglin.Learning.Wpf` (Check for a new version and Send feedback from the core); the window
rules **W.8–W.14 built in the code** (the plan had claimed W.8–W.10): Hide menu (F2), Ask the AI (optional) on its own tab, Send feedback
about this page, Fold the modules, the Print tab, the courses each module's outcomes meet, ScreenFit at 1280 × 720; **the five free Tools**
(D8: the free ladder editor, the number converter, the truth table and logic rung, Ohm's law, Check a report; `src/Learning.Shell/Tools/`);
**the outcome map** (D9: Florida's ETS1542C, ETS2542C, ETS1542, ETS2544C; `tools/make_outcomes.py`, `docs/sources/guides/`; ETS1540's
guide requested); softwareplus.ai/plcplus updated and deployed; 379 tests. **No Store package yet**: Ron builds it after he confirms.
Modules 9, 10 and 12 stay **in development** and are written next (D3). ⚠️ Ron: hand-test 19, the mapping (`docs/REVIEW-LIST.md`).
**Modules 9, 10 and 12 written 2026-12-01** (plan RR.9–RR.14), so all twelve are: **9** analog and process control (transmitters, SCP,
deadband alarms, on/off, PID and tuning with trends), **10** Structured Text and function blocks (a **Structured Text engine** in
`src/Plc.Engine/StructuredText/` with FUNCTION_BLOCKs of the learner's own, and a text editor on the Exercise tab), **12** industrial systems
(HMI messages, a heartbeat watchdog, emergency stops and a two-channel guard, VFDs, dialects); SCP, LIM and PID instructions; new machine
parts in `src/Plc.Scenes/AnalogComponents.cs`; 27 machines from `tools/make-advanced-modules.py` (its source: edit it and run it again); a new
outcome plc.m12.o4; **ETS1540** mapped as a fifth course; UX and PLC-accuracy reviews fixed; Learning Core 1.40.1; 563 tests.
⚠️ Ron: hand-test 20.
**2.0.0 prepared for the Store 2026-12-01** (submitted 2026-12-02; plan "The 2.0.0 package"; **live on the Microsoft Store by 2026-12-11**, Ron; tagged `v2.0.0`):
`artifacts\store\PLCPlus_2.0.0.0_x64_bundle.msixupload` (69.6 MB, identity `DeanEaglin.PLC`), the whole book free with no add-ons, ten screenshots (`StoreShotsTests`), Learning Core 1.40.1.
**3.0.0 prepared for the Store 2026-12-10: 3.0.0.0 is ready but held; Ron releases 3.1.0.0, with the Resources tab (W.19), instead** (Ron, 2026-12-11; plan "The 3.1.0 package": Neon in Antigravity researches the resources into `docs/resources.json` and `docs/RESOURCES.md`, another session builds the tab in Learning Core, then Claude adds it here). Merged to `main` 2026-12-11 from `learningcore-3.0-pilot`; plan "The 3.0.0 package"):
upgraded to **Learning Core 3.1.2** (shared shell controls, splash screen, dedicated Feedback tab with opt-in diagnostics, Quick Search `Ctrl+K`, Study Marks & Bookmarks, 5-Minute Daily Review, Reading Themes & Comfort, Structured Zero-PII AI Tutor, Study Guide / Portfolio / Signed Certificate exports, Auto-Sync Backups, Instructor Dashboard & Course Packs with clean removal, `plusbook-plc://` protocol activation); all 49 `Learning.Cli check --strict` items fixed (`0 problems`), `ContentValidator` clean, 4 access-key clashes fixed, `Redeem an access code` hidden (free book), **572 / 572 tests pass** (530 engine, 16 editor, 26 shell); `manual-test\PLCPlus.exe` rebuilt; `artifacts\store\PLCPlus_3.0.0.0_x64_bundle.msixupload` (**80.9 MB**, `DeanEaglin.PLC` `3.0.0.0`, family name `DeanEaglin.PLC_xs303fgqvwdg8`, `plusbook-plc`, content `3.0.0` verified); ten redrawn screenshots; `docs/release/STORE-SUBMISSION.md` and `softwareplus.ai/plcplus` updated for 3.0.0. 3.0.0.0 is not uploaded; the next build to release is 3.1.0 with the Resources tab.

**3.5.0 on Learning Core 3.6.1 (2026-12-16; Ron: the release once planned as 3.1.0.0 is now 3.5.0)**: Astra's college review added the Resources tab (W.19, 30 resources); the 3.5 parts in PLC+'s own window (`src/Learning.Shell/MainWindow.Flow.cs`; LearningCore `docs/OWN-WINDOW-3.5.md`): W.21 the tabs in flow order in three colored groups, Next ▸ / ◂ Previous through Learn → Example → Laboratory → Exercise → Review → the next item (Alt+PgDn/PgUp a step, Ctrl+Shift+PgDn/PgUp an item), Ctrl+3 Laboratory and Ctrl+4 Exercise; W.22 Contribute… on the Feedback tab and instructors' contributions (bundled `content/plcplus-foundations/contributions.json`, live from `softwareplus.ai/plcplus/contributions.json`). The simulator, the editor and the Tools are unchanged. Free in full: no promotional-code button. 578 tests (530 engine, 16 editor, 32 shell, `FlowTests` new); strict gate 0. ⚠️ Ron: hand-test round "3.5.0" in `docs/MANUAL-TESTING.md` (`manual-test\PLCPlus.exe`); then the 3.5.0.0 package (plan 3.1.3–3.1.4).

**3.6.0 on Learning Core 3.6.6 (2026-12-22; 3.5.0 never packaged, so it becomes 3.6.0)**: the core draws `[[illustration: …]]` (PLC+'s copy
and its validator case deleted; `MarkdownView.DefaultContentFolder` set), flashcards in theme ink, labelled report totals; strict gate 0, fair
quizzes, 0 warnings, 583 tests. ⚠️ Ron: hand-test round "3.6.0" in `docs/MANUAL-TESTING.md` (`manual-test\PLCPlus.exe` 3.6.0); the
3.6.0.0 msixupload waits for his review (plan "3.6.0 on Learning Core 3.6.6").

**The goal now (Ron, 2026-11-05, D24): the instructors' release.** PLC+ 1.0 on the Microsoft Store, hidden (direct link only), for
the PLC instructors who give feedback; modules 1–8 and 11 written; a testing guide at softwareplus.ai/plcplus/testing/. Plan phases
10 (content for 6, 7, 8, 11), 11 (the release gate) and 12 (Store, testing guide, site).

### Read these first

| File | What it is |
|---|---|
| `docs/DEVELOPMENT-PLAN.md` | **The work breakdown**: phases, tasks, marks, open questions. Start here |
| `docs/REVIEW-LIST.md` | Everything waiting for Ron, in one list. Keep it current with every ⚠️ |
| `docs/OUTCOMES.md` | The outcomes and their mapping to Florida's PLC course guides (`python tools/make_outcomes.py` writes it and `outcome-map.json`) |
| `docs/PLAN.md` | Decisions with Ron and why, the architecture, how the engine and grader work |
| `docs/SPECIFICATION.pdf` | Ron's specification: requirement IDs FR-1…13, NFR-1…9 |
| `docs/MANUAL-TESTING.md` | Ron's hand-tests and the hand-test build command |
| `docs/CONTENT-FORMAT.md` | How modules, items, Reference pages and widgets are written |
| `docs/LAB-COMPARISON.md` | The reference programs on the lab's Allen-Bradley PLC |
| `docs/INSTRUCTOR-REVIEW.md` | What the instructors review in the preview, and how to send notes |

## Layout

```
PLCPlus.slnx
(Learning Core)          the shared learning engine and the PDF report: the packages Eaglin.Learning.Core and Eaglin.Learning.Reports.Pdf
                         from C:\nuget-local, built from ..\LearningCore (plan 13.1; its own tests are there)
src/Learning.Shell/      the WPF program, PLCPlus.exe (ViewModels/: the window's state, MVVM; ReportScreens.cs: hand in and check reports;
                         Tools/: the free Tools on the Learning Core's ToolShelf)
src/Plc.Engine/          program model (JSON), PlcRuntime (scan cycle), validator, instruction contract
src/Plc.Dialects.Iec/    Generic IEC 61131-3 instructions
src/Plc.Scenes/          simulated machines (JSON scenes, components)
src/Plc.Grading/         challenges and the grader (implements Learning.Core.IChallengeRunner)
src/Plc.Editors/         the ladder editor's model: every edit, undo/redo, declare on first use (no UI)
content/plcplus-foundations/   modules/ (module.md + one .md per item), reference/, scenes, challenges, programs (copied beside the exe)
tools/ContentValidator/  checks a content package: dotnet run --project tools/ContentValidator
tests/Plc.Engine.Tests/  engine, instructions, scenes, grading
tests/golden/            reference programs R01–R11 (+ .trace.txt), written by tools/make-golden-cases.py
tools/make-phase2-content.py  wrote the six scenes, challenges and example programs (the JSON is the source now)
tests/Plc.Editors.Tests/       the editor, including building a program and passing a challenge
tests/Learning.Shell.Tests/     the window itself on a WPF thread (WindowRoomTests: the window's room; ReadinessTests: W.8–W.14 and the Tools).
                         Memory is shared with other sessions: run it a class at a time (--filter FullyQualifiedName~ReadinessTests)
tools/make_outcomes.py   docs/OUTCOMES.md and content/plcplus-foundations/outcome-map.json (W.13), from the content and the guides' mapping
tools/make-advanced-modules.py  modules 9, 10 and 12's scenes, challenges, programs, Example programs and questions (the source: edit and rerun)
tools/capture-window.ps1 photographs the window (PrintWindow) and presses buttons by UI Automation
packaging/               AppxManifest.xml, pack.ps1, make-msixupload.ps1, run-wack.ps1, make-store-assets.ps1 (from Author+)
store/                   images/ (listing art, drawn by make-store-assets.ps1), screenshots/ (ten, 1427 × 864, from `StoreShotsTests`)
docs/release/            STORE-SUBMISSION.md (Partner Center field by field), LAB-INSTALL.md
```

**Build and test:** `dotnet build PLCPlus.slnx`, then `dotnet test PLCPlus.slnx` (`tests/Plc.Engine.Tests`, `tests/Plc.Editors.Tests` and the window's `tests/Learning.Shell.Tests`) (on a fresh computer, first run `..\LearningCore\build\pack.ps1`).
**The Store package:** `.\packaging\make-msixupload.ps1` (add `-IdentityName … -Publisher … -VerifyFamilyName` for the real one), then
`.\packaging\run-wack.ps1` (administrator); see `docs/release/STORE-SUBMISSION.md`.
**The old review build** (no longer offered; 1.0 comes from the Store) (self-contained, gitignored `review\`): `dotnet publish src/Learning.Shell/Learning.Shell.csproj -c Release
-r win-x64 --self-contained true -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true
-p:EnableCompressionInSingleFile=true -p:DebugType=none -o review/PLCPlus-preview`, copy `docs/INSTRUCTOR-REVIEW.md` in, and zip it.

## Rules for this repository

- **Stay with what we know works for our software** (Ron, 2026-11-04):
  - MSIX on the Microsoft Store, not Velopack;
  - WPF drawing, not SkiaSharp;
  - .NET's own cryptography, not SQLCipher.

  Ask before adding a library the other programs do not already use.
- **The Learning Core is the shared engine** for this and Ron's other learning software (Ron, 2026-11-04). It covers
  reporting results, submission that works on every platform or straight to the instructor, and many learners on one
  computer. Keep it subject-neutral: nothing PLC-specific goes in `Learning.Core`, and the architecture test enforces it.
- **Deterministic:** the engine and scenes run only on the simulated clock (`PlcRuntime.NowMs`), never the wall clock. The
  same program and scenario always grade the same way (NFR-3).
- **Every instruction's behaviour is pinned by tests** in `Plc.Engine.Tests` and by the golden traces in `tests/golden/`.
  Changing one changes how work is graded, so it is a deliberate act: rewrite the traces with `PLCPLUS_UPDATE_GOLDEN=1`, read
  the diff, and note it in `docs/LAB-COMPARISON.md` if it touches what the lab compares.
- **Offline, and nothing sent:** no network calls with learner data (NFR-2). Progress leaves only as files the learner saves.
- **Content is data:** lessons, scenes and challenges are files in `content/`, not code (NFR-4).
- **Words for a beginner:** validation messages, failed tests and hints say what happened and what to do. Never show
  colour alone: power is green **and** thick **and** TRUE.
- **Modules → items** (Ron, 2026-11-04, D20): every item has the tabs Learn, Example, Exercise, Laboratory (2026-11-15), Reference
  and My notes (2026-11-15); a module's first
  page shows prerequisites (recommended, not enforced), outcomes, topics and items; its last item is the module check. PLC
  instructors will review the flow, so expect it to change. Run the content validator after editing content.
- **The instructors' review site** (https://softwareplus.ai/plcplus/review/) is generated from this repo: after changing content or
  `docs/INSTRUCTOR-REVIEW.md`, run `python tools/make-review-site.py`, then in `..\SoftwarePlus` `.\deploy.ps1 -Status` and
  `.\deploy.ps1 -Only plcplus -Reason "PLC+: …"`.
- `PLCPLUS_DATA=<folder>` points a run at its own learners' folder and settings (for captures and tests), so it never changes a
  tester's learners in `%ProgramData%\PLCPlus`, and never takes the preview's progress.
- Name: **PLC+** in front of a person (Ron, 2026-11-04); `PLCPlus` in code, folders and the exe.
- **The AI is optional** (Ron, 2026-11-15: "make the shell AI enabled (optional)"; it was "no AI in Phase 1" until then). It goes
  only through the shared AI Manager (`src/Learning.Shell/PlcAi.cs`), sends a question and the book's words, never learner data, and
  PLC+ works fully without a key. Every release moves to the latest AI Manager first (plan R.1). The lab PLC is **Allen-Bradley**: the engine is compared against it, and Rockwell is the
  first vendor dialect. Ron signs content packages when they are published; the key never goes in git.

## Portfolio conventions that apply

- Plan in `docs/DEVELOPMENT-PLAN.md`: no icon = to do, ⚠️ = waiting for Ron, ✅ = Ron verified. Never mark ✅.
  Update the plan in the same commit as the work.
- Development cycle: works with tests → UX review (`ux-reviewer`) → Ron's hand-test → back to code.
- `..\USABILITY-CHECKLIST.md` for every screen; a hand-test exe in `manual-test\` (gitignored).
- About: "Created by Dr. Ron Eaglin" with his picture, and links to `softwareplus.ai/plcplus` and all programs (the Store
  link once there is a Store ID).
- See the window with PrintWindow and UI Automation only (`tools/capture-window.ps1`), never a screen grab or keystrokes.
