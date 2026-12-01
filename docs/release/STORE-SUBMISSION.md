# PLC+ — Microsoft Store submission (2.0.0)

**2.0.0 (package 2.0.0.0), prepared 2026-12-01** (Ron, 2026-12-01: *"prepare a 2.0.0.0 version for every book with all the elements
for the publish … We are going with the 2.x.x.x due to the core changes"*; `..\PLUSBOOK-2.0-PACKAGE.md`). **1.1.0 is live** (tag
`v1.1.0`); the 1.2.0 planned in the readiness round becomes 2.0.0 and was never packaged. 2.0.0 carries **all twelve modules**
(9, 10 and 12 written 2026-12-01: analog and PID, Structured Text and function blocks, industrial systems), **the five free Tools**,
the PlusBook window rules **W.8–W.14** (the path hides to the left, Ask the AI on its own tab, feedback about a page, Fold the modules,
the **Print** tab, the courses each module's outcomes meet, every screen at 1280 × 720), on **Learning Core 1.40.1** and AI Manager
1.9.0. **The whole book is free: no add-ons.** In Partner Center: PLC+ → **Update** → Packages (the 2.0.0.0 upload), Store listings
(§11 and the ten screenshots of §8), Additional Testing Information (§10), then Submit. Visibility stays public and discoverable.

| Who | Step |
|---|---|
| **Ron** | WACK on `artifacts\store\PLCPlus_2.0.0.0_x64_bundle.msixupload` (`.\packaging\run-wack.ps1`, administrator), then upload it (Packages) |
| **Claude** | the rest of the submission in Partner Center: the listing (§11), the ten screenshots in order (§8), the testers' notes (§10), Submit |
| — | Add-ons: **none** (PLC+ is free, the whole book) |

---

*The history below is the 1.0 and 1.1 submissions; §2–§11 are current for 2.0.0.*

**1.0.0.0 is live on the Store** (Ron, 2026-11-17), first hidden for the instructors, **public and discoverable since 2026-11-18** (Ron, plan 12.3). **1.0.1** was prepared 2026-11-17 and **never
submitted**; **1.1.0** replaces it (Ron, 2026-11-23: "Prepare an update package for PLC+"). It is an update to the same product:
the same identity and listing, a new package, and the listing, screenshots and notes refreshed. It carries 1.0.1's textbook
features (the seven tabs, examples to try, Read aloud, My notes and the Glossary, Ask the AI, Pop out) and the PlusBooks' new
window (plan W.1–W.7: PlusBook Tools, PlusBook Learning folding down, Collapse Menu, help hiding to the right, the start screen
in sections with About PlusBooks, "In development"), Help ▸ Send feedback (F.1), on Learning Core 1.10.2. In Partner Center:
PLC+ → **Update** (a new submission) → Packages, Store listings, then Submit. If an unsubmitted 1.0.1 draft is still there,
replace its package with 1.1.0's.

Everything needed to put **PLC+** on the Microsoft Store, in order, with the values to type and the commands to run.
Copied from Author+ (`..\AuthorPlus\docs\STORE-SUBMISSION.md`), which went through the same steps on 2026-11-05.

**Visibility:** the listing has been **public and discoverable since 2026-11-18** (Ron, plan 12.3; it was hidden for the
instructors before that, D24). Leave Availability as it is; this update changes nothing there (§9). Modules 1–8 and 11 are written; 9, 10 and
12 say "In development".

Publisher account: publishing as **Dean Eaglin** (the same account as SMADA, Statistle, Author+ and the others).

---

## 1. Where this stands

| | Item | State |
|---|---|---|
| ☑ | Store name **PLC+** reserved in Partner Center | Ron, 2026-11-04 |
| ☑ | The package identity name and the Store ID, from Partner Center | §2 (2026-11-05) |
| ☑ | `packaging/AppxManifest.xml` — identity, tiles, one capability (`runFullTrust`) | in the repo |
| ☑ | `packaging/pack.ps1`, `make-msixupload.ps1`, `run-wack.ps1` — from Author+ | in the repo |
| ☑ | `packaging/make-store-assets.ps1` — every tile, listing image and `PLCPlus.ico`, drawn from one mark | 52 tiles, none over WACK's size cap |
| ☑ | The icon: one rung of ladder logic in white on steel blue, the amber "+" as the coil | ⚠️ Ron to look (`store/images/asset-contact-sheet.png`) |
| ☑ | `src/Learning.Shell/app.manifest` — PerMonitorV2 (WACK needs it) | in the repo |
| ☑ | Version **1.1.0** (`Directory.Build.props`, `PlcPlusVersion`); 1.0.0.0 is live; 1.0.1 never submitted | 2026-11-23 |
| ☑ | A `.msixupload` builds end to end with the development identity (68.8 MB) | 2026-11-05 |
| ☑ | **The textbook features, prepared as 1.0.1 and shipping in 1.1.0** (plan 13.2–13.16: the seven tabs, My notes, Ask the AI, the Reader and the Read link, the examples to try on the Example tab, Pop out for every tab) | 2026-11-17, Ron: "Prepare a release for PLC+" (plan 13.12) |
| ☑ | Privacy page updated for Ask the AI and Google voices (effective 2026-11-17) | §4; deployed 2026-11-17 |
| ☑ | Program page, help and testing guide say seven tabs and the new features | §4; deployed 2026-11-17 |
| ☑ | (1.0.1, never submitted) package, WACK PASS 23 of 24, screenshots and listing prepared | 2026-11-17 |
| ☑ | **1.1.0 ships from `main`** with the textbook features and the PlusBooks' new window (plan W.1–W.7, F.1); Release build, 373 tests and the content validator pass | 2026-11-23 |
| ☑ | The privacy page has "Feedback you send" (plan F.3), live | 2026-11-23 |
| ☑ | Program page, help and testing guide say 1.1.0 and the new window | §4; **committed, not deployed** (Ron deploys with the submission) |
| ☑ | Submission package built with the real identity: `artifacts\store\PLCPlus_1.1.0.0_x64_bundle.msixupload` (69.2 MB), family name `DeanEaglin.PLC_xs303fgqvwdg8` checked | §6, 2026-11-23 |
| ☑ | **WACK on 1.1.0.0 (Ron):** it needs administrator rights (a UAC prompt) and runs the program on screen for a few minutes, so it was left for Ron. Expected: overall PASS, 23 of 24 | §7 — **Ron ran it 2026-11-23: overall PASS, 23 of 24** (only Blocked executables, optional; `artifacts\wack-report.xml`) |
| ☑ | Nine screenshots, 1424 × 836, in `store/screenshots/`, retaken from the 1.1.0 package's program (the new window; the start screen in sections) | §8, 2026-11-23 |
| ☑ | **Ron: hand-test 18** (`docs/MANUAL-TESTING.md`), WACK, deploy SoftwarePlus (`.\deploy.ps1 -Only plcplus`), then in Partner Center: the 1.1.0 package, the listing (§11: description, What's new, 20 features), the nine screenshots in order, the testers' notes (§10), visibility left public and discoverable (as since 2026-11-18), **Submit** | §9 — **Submitted for certification 2026-11-23** (Submission 3): Ron uploaded the package; Claude entered the listing (description, What's new, 20 features), the nine new screenshots and the testers' notes, deployed softwareplus.ai/plcplus, and submitted. Visibility unchanged (public). **Live 2026-11-24** (tag `v1.1.0`) |
| ☑ | **2.0.0** in `Directory.Build.props` (`PlcPlusVersion`) and the content manifest (`content/plcplus-foundations/manifest.json`); About, Send feedback and the reports read it from the assembly | 2026-12-01 |
| ☑ | Learning Core **1.40.1** (the latest in `C:\nuget-local`), AI Manager **1.9.0** (the latest); tests: engine 530, editor 16, window 18 (with the new `StoreShotsTests`), the content validator clean | 2026-12-01 |
| ☑ | `packaging/make-msixupload.ps1`: `SHA256.HashData` (PowerShell 7 only) replaced by `SHA256.Create().ComputeHash(...)`, so it runs in Windows PowerShell 5.1 | 2026-12-01 |
| ☑ | **The 2.0.0 package** with the real identity: `artifacts\store\PLCPlus_2.0.0.0_x64_bundle.msixupload` (**69.6 MB**; bundle 70.2 MB, symbols 0.2 MB), identity `DeanEaglin.PLC` 2.0.0.0 read back from the package, family name `DeanEaglin.PLC_xs303fgqvwdg8` checked | §6, 2026-12-01 |
| ☑ | Ten screenshots, 1427 × 864, in `store/screenshots/`, drawn from today's build by `StoreShotsTests` (§8) | 2026-12-01 |
| ☐ | **Ron:** hand-test 20 (`manual-test\PLCPlus.exe`, now 2.0.0), WACK (§7), upload the package | Ron |
| ☐ | **Claude:** the listing (§11), the screenshots (§8), the testers' notes (§10), Submit | after Ron's upload |

**The deploy of the site (2026-11-17):** the PLC+ examples session's `deploy.ps1 -Only plcplus` failed on the server's install
step (log `%LOCALAPPDATA%\SoftwarePlus\deploy\runs\20261117-164942-23896.log`), then Ron said go: deployed 20:19 the same day
(run `20261117-201945-25976`, a -Reason without brackets).

---

## 2. The identity

| Field | Value | Where it lives |
|---|---|---|
| `Package/Identity/Name` | `DeanEaglin.PLC` (Partner Center, 2026-11-05) | passed to the build as `-IdentityName` |
| `Package/Identity/Publisher` | `CN=E88392BA-A722-4B3A-8372-04403A55AA63` | passed as `-Publisher`; account-wide, the same for every program |
| `PublisherDisplayName` | `Dean Eaglin` | already in `packaging/AppxManifest.xml` |
| Package family name | `DeanEaglin.PLC_xs303fgqvwdg8` | printed by `-VerifyFamilyName`; must equal Partner Center's |
| Store ID | `9NK6K23SSR27` — https://apps.microsoft.com/detail/9NK6K23SSR27 | `StoreUpdates.StorePage` in `src/Learning.Shell/StoreUpdates.cs` |

The package identity cannot be changed after the first submission, so copy it exactly.

## 3. What to do with the two values (Claude, once Ron sends them)

1. `src/Learning.Shell/StoreUpdates.cs`: `StorePage = "https://apps.microsoft.com/detail/<Store ID>"`. That turns on About's
   Store line (hidden until then) and lets Help ▸ Check for a new version ask the Store.
2. Rebuild (§6) with `-IdentityName`.
3. The testing guide's install link (`site/plcplus/testing/`, the element `store-link`) and the program's page get the Store
   link; deploy SoftwarePlus.
4. `..\CLAUDE.md` tables (About links, Check for a new version) get PLC+'s row.

---

## 4. The pages on softwareplus.ai

Both are linked from the program (Help ▸ Testing guide and feedback, About), so they must be live before the release.

```powershell
cd ..\SoftwarePlus
.\deploy.ps1 -Status
.\deploy.ps1 -Only plcplus -Reason "PLC+: privacy policy and the instructors' testing guide"
```

- Privacy: https://softwareplus.ai/plcplus/privacy/ — PLC+ collects nothing and sends nothing.
- Testing guide: https://softwareplus.ai/plcplus/testing/ — `noindex`, for the invited instructors.

---

## 5. The version

`Directory.Build.props` → `<PlcPlusVersion>2.0.0</PlcPlusVersion>` (and the content manifest's `version`). The package version
is `2.0.0.0` (the Store needs the fourth part to be 0). Every later upload needs a higher version (2.0.1, 2.1.0, …). 2.0.0 is
higher than 1.1.0.0 (live); 1.2.0 was planned and never packaged.

## 6. Build the submission package

```powershell
.\packaging\make-store-assets.ps1        # only when the artwork changes
.\packaging\make-msixupload.ps1 -IdentityName 'DeanEaglin.PLC' `
    -Publisher 'CN=E88392BA-A722-4B3A-8372-04403A55AA63' -VerifyFamilyName `
    -OutputDirectory artifacts\store
```

It runs in Windows PowerShell 5.1 (since 2026-12-01 the family name is hashed with `SHA256.Create().ComputeHash`).

Output: `artifacts\store\PLCPlus_2.0.0.0_x64_bundle.msixupload` (69.6 MB, 2026-12-01: the program, .NET, and the lessons, machines and
questions in `content\plcplus-foundations`). The package is **unsigned** on purpose: the Store signs it. The content needs
no signature of its own in this release, because it ships inside the package the Store signs (plan 12.5).

## 7. Run the certification kit (Ron)

```powershell
.\packaging\run-wack.ps1
```

It asks for administrator rights, tests the newest bundle in `artifacts\` and prints a summary. It runs the program on screen
for a few minutes; leave the computer alone while it does. Expected, as for every program in the family: **overall PASS, 23 of
24**, the one failure being **Blocked executables** (optional; it comes from inside the .NET runtime).

## 8. Screenshots

`store/screenshots/`, 1427 × 864 (Partner Center wants at least 1366 × 768), drawn on 2026-12-01 from the 2.0.0 build by the
window's own rendering, with a fresh learner "Maria Gomez":

```powershell
$env:PLCPLUS_SHOTS="<folder>"; dotnet test tests/Learning.Shell.Tests --filter FullyQualifiedName~StoreShotsTests
```

then copy the `store-*.png` into `store/screenshots/`. Upload them in this order, with these captions:

| # | File | Caption |
|---|---|---|
| 1 | `store-01-example-8-1.png` | Watch a working program run a machine: step logic on a stamping station, the ladder live beside it |
| 2 | `store-02-pid-9-5.png` | New: analog and PID control — a PI loop holds a water bath, with its trend |
| 3 | `store-03-structured-text-10-1.png` | New: Structured Text, each line's values shown as the program runs |
| 4 | `store-04-exercise-5-3.png` | Write your own ladder program and check it: a garage door with limit switches |
| 5 | `store-05-drive-12-4.png` | New: industrial systems — a conveyor on a variable-frequency drive |
| 6 | `store-06-learn-5-2.png` | Read each lesson, or hear it read aloud |
| 7 | `store-07-module-6-courses.png` | Each module shows what you will be able to do and the courses those outcomes meet |
| 8 | `store-08-print-6.png` | New: the Print tab — the whole module as text, to print or keep |
| 9 | `store-09-tools.png` | Five free Tools: a ladder editor, a number converter, a truth table, Ohm's law, Check a report |
| 10 | `store-10-my-progress.png` | My progress: outcomes, what to review, time on task, the module checks |

## 9. Partner Center, field by field

Open PLC+ → **Start your submission**.

### Pricing and availability

- Markets: **All** (the instructors may be anywhere; nothing in PLC+ is limited by country).
- **Visibility — public and discoverable since 2026-11-18** (Ron, plan 12.3): leave it as it is. (For the first release it was
  hidden, D24: Public audience → **Make this product available but not discoverable in the Store** → Direct link only.)
- Schedule: **as soon as it passes certification**.
- Base price: **Free** (question 2). No free trial, no sale.

Later, for the release to students: change Discoverability to **Make this product available and discoverable in the Store**.
That is a new submission with no new package needed.

### Properties

- Category: **Education**, subcategory **Instructional tools** (as SMADA and Statistle).
- Privacy policy URL: `https://softwareplus.ai/plcplus/privacy/`
- Website: `https://softwareplus.ai/plcplus/`
- Support contact: `ron.eaglin@gmail.com`
- Product declarations:
  - Purchases outside the Microsoft commerce engine — **No**.
  - Tested to meet accessibility guidelines — leave unchecked.
  - Depends on non-Microsoft drivers or NT services — **No**.
  - Can run on Windows in S mode — **No** (a `runFullTrust` desktop app cannot).
- **Cryptography:** PLC+ uses .NET's own cryptography (AES to lock each learner's progress file with their PIN; ECDSA to sign
  progress reports so an instructor can check them). That is standard, mass-market encryption for protecting the user's own
  data, which the export rules exempt. If Partner Center asks, answer **Yes, it uses cryptography**, and confirm it is limited to
  authentication, data integrity and the protection of the user's own files. (Author+ answered No because it uses only Windows'
  DPAPI; PLC+ does more, so say yes.)
- System requirements: Windows 10 version 2004 (build 19041) or later, x64, about 250 MB of disk, 4 GB RAM.

### Age ratings

The IARC questionnaire: everything **No / None**, which gives **3+ / Everyone**. No violence, no user-to-user interaction, no
personal information collected or shared, no location, no advertising, no unrestricted internet access (the only connection is
the Store's own, when the user asks for a new version).

### Store listing (English)

Paste the copy in §11. Upload the screenshots (§8) and the images:

| Slot | File |
|---|---|
| Store logo 300 × 300 | `store\images\StoreLogo-300x300.png` |
| Box art 1:1 | `store\images\BoxArt-1080x1080.png` |
| Poster art 2:3 | `store\images\PosterArt-720x1080.png` |
| Super hero art | **leave empty** (the Store says it must not show the product's title, and ours does) |
| Hero 16:9 | `store\images\HeroImage-1920x1080.png` |

Do not upload `asset-contact-sheet.png`; it is the proof sheet.

### Packages

Upload `artifacts\store\PLCPlus_2.0.0.0_x64_bundle.msixupload` (the one built with the real identity, §6). Remove 1.1.0's package
from the submission if Partner Center carries it over.

### Add-ons

**None.** PLC+ is free, the whole book (twelve modules); nothing is sold inside it. Tick Windows 10/11 Desktop only.

The Super hero art slot is left empty: the Store says it must not show the product's title, and both hero images do.
The notes for the testers (§10) now go on Partner Center's **Additional Testing Information** page, not Submission options.

### Additional Testing Information, then Submit

Paste the notes in §10 on the **Additional Testing Information** page, then **Submit to the Store** (Ron).

---

## 10. Notes for the certification testers

> **runFullTrust.** PLC+ is a Win32 desktop application (WPF on .NET 10) distributed as an MSIX package, which needs the
> `runFullTrust` restricted capability to run as an ordinary desktop process. It reads its own lessons from the package and
> keeps each learner's progress in `C:\ProgramData\PLCPlus\Learners`, which every account on the computer shares (several
> students use one lab computer, each with a PIN-locked file of their own). It needs no administrator rights, installs no
> drivers or services, and touches no other application's data.
>
> **Network.** PLC+ works offline and sends nothing about its users. It connects only when the user asks: Help › Check for a
> new version (the Microsoft Store), the optional Ask the AI on an item's My notes tab and the optional Google voices for Read
> aloud. Those two work only after the user enters their own key from an AI company or Google in AI › AI settings, and send the
> user's question and the lesson's text (the book's words), never the learner's name, progress or notes. Without a key they say
> what they need and everything else works. Links to help pages and Help › Send feedback open in the user's web browser.
>
> **How to try it.** On the first screen open Who is learning? (the green section) and press New learner, type any name and a
> 4-digit PIN, and keep or skip the recovery code. The modules open on the left, under PlusBook Tools. Choose Module 5 › 5.2, then the Examples tab: it opens on "Example 2: the machine",
> where a working program runs a simulated pump; press Start and Stop on the machine. On 6.1's Examples tab, Example 1 is a small timer program running
> live: hold Go down. The Exercise tab is the same machine with an empty program to build. Nothing needs
> a sign-in, an account or a purchase.
>
> **Audience.** PLC+ is public and free, with no purchases. Students and the PLC instructors reviewing the course use it; all twelve
> modules are written. The Tools page (in PlusBook Tools at the top of the path) opens five free tools in windows of their own.
>
> **Privacy policy:** https://softwareplus.ai/plcplus/privacy/

---

## 11. Listing copy, ready to paste

**Product name**

```
PLC+
```

**Short title**

```
PLC+
```

**Short description** [1000]

```
Learn PLC programming at home, with simulated machines in place of real hardware. PLC+ takes you from electrical and logic basics through ladder logic, timers, counters and sequencing to analog and PID control, Structured Text and industrial systems: read a lesson (or hear it read), try the idea in a small program running live, run a working example on a machine, then write your own program and check it. Twelve modules and five tools, all free. Progress stays on your computer, and a signed PDF report shows your instructor what you have done.
```

**Description** [10000]

```
PLC+ is the self-paced half of a PLC course: everything you can learn before you stand in front of a real controller. The lab is the other half. It is a PlusBook, a textbook that runs, and the whole book is free.

TWELVE MODULES, ALL WRITTEN
Electrical foundations, logic and number systems, relay control, PLC fundamentals, basic ladder programming, timers and counters, data and math, sequencing and state machines, analog and process control (4-20 mA, scaling, alarms, on/off control, PID and tuning), Structured Text and function blocks, troubleshooting, and industrial systems (HMI, networks and a heartbeat watchdog, machine safety, variable-frequency drives, vendor dialects). Each module ends with a check.

THE COURSES IT FOLLOWS
PLC+ follows Florida's PLC course guides: ETS1542C and ETS1542 Introduction to Programmable Logic Controllers, ETS2542C Programmable Logic Controllers, ETS2544C, and ETS1540 Industrial Applications Using PLCs and Robotics. Each module's page shows what you will be able to do and the course outcomes it meets, so you and your instructor can see how it fits your course.

LEARN IN ITEMS
Each item has its tabs: Learn (the lesson, which PLC+ can read aloud), Example (examples to try and a working program on a simulated machine, with a common mistake to see go wrong), Exercise (write your own program, or answer practice questions), Laboratory (the lab exercise for the real PLC), Review (takeaways, key terms, flashcards and a self-test), Reference (the symbols and rules on one page), My notes, Ask the AI (optional) and Print (the whole module as text, to print or keep; never an answer key).

MACHINES IN PLACE OF HARDWARE
Pilot lights, a motor starter, a traffic light, a garage door, a tank, a sorting conveyor, pumps, cylinders, a stamping station, a water bath and an oven under PID control, 4-20 mA transmitters, valves, a conveyor on a drive, an HMI, a safety guard and more. Press their buttons, block their sensors, break a wire, and watch the program live beside them.

WRITE LADDER LOGIC AND STRUCTURED TEXT
A ladder editor made for beginners: contacts, coils, set and reset, edges, timers (TON, TOF, TONR), counters, compares, math, moves, SCP scaling, LIM and PID. A Structured Text editor with IF, CASE, loops, timers and function blocks of your own, each problem shown with its line. Every change runs straight away. Check my program runs the machine through its tests and says, in plain words, which one failed; Replay shows the failure step by step. Names follow IEC 61131-3, with the Allen-Bradley name beside each one.

TROUBLESHOOT
Find the fault on a machine with a broken sensor, a failed output or swapped wiring, and fix a program that almost works, the way a technician does on the floor.

FIVE FREE TOOLS
The free ladder editor (any program on any of the book's machines), the number converter (binary, hex, BCD), the truth table and logic rung, Ohm's law and circuits, and Check a report for instructors. Each opens in a window of its own, beside a lesson.

PROGRESS AND REPORTS
Many learners can share one computer: each has a progress file locked with a PIN. My progress shows the path, the outcomes mastered, what to review and the time spent. At each module check, PLC+ makes a signed PDF report to hand in; an instructor checks it in PLC+ to see it has not been changed.

ROOM TO WORK
The path hides to the left (F2) and help hides to the right (F1), so a machine and its program get the whole window; Fold the modules shows one row per module. Every screen fits a 1280 x 720 display. Send feedback about this page tells the author which page you mean.

OFFLINE AND PRIVATE
PLC+ works without an internet connection, has no accounts and no advertising, and sends nothing about you anywhere. Progress leaves the computer only as files you save yourself. The optional AI and Google voices send only your question and the book's words, and only once you have set them up with your own key.
```

**Product features** [up to 20]

```
All twelve modules: electrical basics to industrial systems
Simulated machines in place of real PLC hardware
Analog signals, scaling, alarms and PID control with live trends
Structured Text and function blocks, with each line's values
Variable-frequency drives, HMI messages, safety and watchdogs
A ladder editor for beginners: every change runs straight away
Check my program says which test failed, in plain words
Replay a failed test step by step
Every lesson has a working example on a machine like the exercise's
Find-the-fault machines and programs to fix
Five free Tools: ladder editor, numbers, truth table, Ohm's law, reports
Print tab: the whole module as text, to print or keep
Each module shows the Florida course outcomes it meets
Hear any page read aloud; your own notes and a Glossary
IEC 61131-3 names, with the Allen-Bradley name beside each one
A window with room: the path and help hide; fits 1280 x 720
Many learners on one computer, each with a PIN-locked progress file
Signed PDF progress reports to hand in; instructors can check them
Optional Ask the AI, on its own tab, with your own key
Free, works offline, sends nothing about you
```

**Search terms** [up to 7] — the listing is public, so these are what people search for

```
PLC programming
ladder logic
PLC simulator
industrial automation
Structured Text
programmable logic controller
PID control
```

**What's new in this version**

```
New in 2.0.0:
- All twelve modules are written. New: Module 9 Analog and process control (4-20 mA, scaling with SCP, alarms with a deadband, on/off control, PID and tuning, with live trends), Module 10 Structured Text and function blocks (a Structured Text editor; IF, CASE, loops, timers and function blocks of your own), Module 12 Industrial systems (HMI, networks and a heartbeat watchdog, machine safety, variable-frequency drives, vendor dialects). New machine parts: transmitters, valves, heated processes, a drive, a two-channel guard.
- Five free Tools: the free ladder editor, the number converter, the truth table and logic rung, Ohm's law and circuits, and Check a report.
- The Print tab: the whole module as text, to print or keep.
- Each module's page shows the courses its outcomes meet (ETS1542C, ETS1542, ETS2542C, ETS2544C, ETS1540).
- More room: the path hides to the left (F2), Fold the modules, help hides to the right (F1); every screen fits a 1280 x 720 display.
- Ask the AI (optional) on its own tab; Send feedback about this page from My notes.
- The PlusBooks' new shared core (Learning Core 1.40).
```

**Copyright and trademark info**

```
© 2026 Ron Eaglin. All rights reserved. Allen-Bradley is a trademark of Rockwell Automation; PLC+ is not affiliated with it.
```

**Developed by**

```
Ron Eaglin
```

---

## 12. After it is live

☐ Copy the live link into the testing guide (`site/plcplus/testing/`, `store-link`) and the program's page; deploy.
☐ Send the instructors the testing guide's address (plan 12.10).
☐ Tag the commit: `git tag v2.0.0` and push the tag (1.1.0 is `v1.1.0`).
☐ Note it in `docs/DEVELOPMENT-PLAN.md` (12.10), `CLAUDE.md` and `..\CLAUDE.md`.
☐ Try Help ▸ Check for a new version in the Store copy.

Certification usually takes a few hours to two days. The likely policy questions are **10.1** (works as described; §10 says how
to try it) and **10.5.1** (a working privacy policy; §4).
