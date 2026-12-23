# PLC+ — hand-tests

**The build to use:** `manual-test\PLCPlus.exe`, rebuilt with this command in the repository folder:

```powershell
dotnet publish src/Learning.Shell/Learning.Shell.csproj -c Release -r win-x64 `
    --self-contained false -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true -o manual-test
```

The `content\` folder is published beside the exe; keep them together.

Record each step as ✅ / ❌ with a note. A ❌ or a note goes back into `docs/DEVELOPMENT-PLAN.md`.


---

## Round — 3.6.0 (Learning Core 3.6.6), 2026-12-22

Open `manual-test\PLCPlus.exe` (already built 2026-12-22 19:38: version 3.6.0, Learning Core 3.6.6). The round "3.5.0" below still
applies (3.5.0 was never released); these are the new things to look at.

1. Help ▸ About and the window title say **3.6.0**.
2. **The picture, drawn by the core:** Module 4 › 4.3 Sensors › Learn. Under "The common sensors": the limit-switch and proximity picture,
   and right under it a small grey line **"AI-generated illustration"**, then the italic caption starting "Touch or no touch?" (the
   caption no longer repeats the AI note). Make the window narrow: the picture shrinks with the column.
3. 🔊 Read aloud on that page: it says "Picture: Two side views … AI-generated illustration." in its turn.
4. **Flashcards in Dark:** View ▸ reading theme **Dark**; open any item's **Review** tab and turn a flashcard (click or Space): both
   faces' words are readable (light ink), the card has a thin border, no light-blue button on hover. Repeat in High Contrast if you like.
5. **The Learn footer:** on an item with an Exercise (e.g. 5.2) the line under Learn points to the Exercise and there is no I have read
   this button; on a reading-only item it says to press **I have read this**.
6. **Report totals:** PlusBook Tools ▸ Hand in a report ▸ everything: the preview and the PDF label the totals ("… required items",
   "Overall score: …", "Score on what you tried: …").
7. The machines, the ladder editor and the Tools work as before (step 7 of round 3.5.0).

---

## Round — 3.5.0 on Learning Core 3.5 (2026-12-16)

Open `manual-test\PLCPlus.exe` (already built: version 3.5.0, Learning Core 3.6.1), sign in, open item 1.1 (PLC+ has no Parts).

1. The tabs are in three coloured groups and every word fits inside its tab: green **Learn, Example, Laboratory, Exercise,
   Review**; blue **Reference, Resources**; amber **My notes, Feedback, Ask the AI, Print**. Hover a tab: the tooltip
   starts with "For learning", "Course and references" or "Your notes and tools".
2. On Learn press **Next: Example ▸** (or Alt+Page Down): it goes through the learning tabs, skipping any marked "–" (nothing on it), and on
   Review reads **Next item: … ▸** (PLC+ calls its topics items). **◂ Previous** walks back. Open **My notes**: the Next button reads **Resume: …**.
3. Under the Example and the Exercise, a line in italics: "Teach with this book? Add an example (an exercise) of your own for this
   page: Feedback tab ▸ Contribute…". A "Laboratory –" tab says "No laboratory exercise for this item. You can contribute
   laboratory or other exercises from the Feedback tab (Contribute…)."
4. **Feedback ▸ Contribute…** opens softwareplus.ai/contribute/ saying "To PLC+ 3.5.0, page …, <the title>." (Do not send it.)
5. Help ▸ About and the window title say 3.5.0.
6. PLC+'s own: **Ctrl+3** opens Laboratory and **Ctrl+4** Exercise (Go ▸ lists them in the new order). On 5.2 press Next ▸ from
   Learn: Example (the pump machine runs), Laboratory (the seal-in lab sheet), Exercise (My program), Review, then **Next item: 5.3 ▸**.
7. The machines and the Tools work exactly as before: on 5.2's Example run the working program and choose A common mistake; on its
   Exercise write a rung, Check my program, Pop out and Close; open Go ▸ Tools ▸ the free ladder editor.
8. **Resources** (blue): the item's websites, videos and books; Scope ▸ Whole book lists all 30.
9. The new splash, Neon's painting, shows at start and goes when the window has drawn (W.15, Ron 2026-12-16).

---

## Hand-test 24 — PLC+ 3.0.0 release readiness (Learning Core 3.1.2), 2026-12-10

**On `learningcore-3.0-pilot`**, `manual-test\PLCPlus.exe` (version **3.0.0**, on **Learning Core 3.1.2**, matching `artifacts\store\PLCPlus_3.0.0.0_x64_bundle.msixupload`). Quick final smoke test before WACK and Partner Center upload:

1. **Startup, About & sidebar polish.** Launch `manual-test\PLCPlus.exe`. Confirm the splash screen opens promptly, **Help ▸ About PLC+…** shows **3.0.0** and **LearningCore 3.1.2**, and the green **PlusBook Learning** block shows `0 of 69 items · 0 of 12 modules complete` with no stale *"written so far"* or *"in development"* text.
2. **Menus & free-book hygiene.** Open **File**, **Learner**, **Go**, **View**, and **Help ▸ For instructors**: confirm sentence-case labels, no duplicate underlined access keys (`Alt` key), **Learner ▸ Redeem an access code…** is hidden (PLC+ is 100% free), and **Help ▸ For instructors ▸ Campus lab and access codes…** shows the plain-English free-book message.
3. **Course pack load & clean removal.** Create a quick test `.coursepack` in **Course pack builder…**, load it via **Learner ▸ Load a course pack…**, confirm the **Class** tab appears, then click **Remove** on the Class tab and verify the tab disappears and any optional-module markers restore cleanly.
4. **Feedback tab & F1 Help.** Open **5.2 ▸ Feedback**: confirm **About this page (5.2)** is checked and **Include technical details…** is **unchecked by default**. Press **F1** and confirm Help describes the **Class** tab, **Feedback** tab, and 3.0 shortcuts (`Ctrl+K`, `Ctrl+D`, `?`).
5. **Core 3.0 features & machines sanity.** Press `Ctrl+K` (Quick Search), switch **View ▸ Reading theme** (Warm sepia / Dark / High contrast), open **5.2 ▸ Examples** and **10.1 ▸ Exercise** (Structured Text) to confirm machines and grading work cleanly at `1280 × 720`.
6. **Protocol activation.** With PLC+ running, run `manual-test\PLCPlus.exe plusbook-plc://item/plc.m5.seal-in?tab=exercise` and confirm the existing window activates and jumps to **5.2 Exercise**.

---

## Hand-test 23 — LearningCore 3.0.0 full feature preview (Phases E–H), 2026-12-07

**On `learningcore-3.0-pilot`**, `manual-test\PLCPlus.exe` (version **3.0.0**, on **Learning Core 3.0.0**). Use a test learner.

1. **Quick Search (`Ctrl+K`, Phase E.2).** Press `Ctrl+K` (or **Go ▸ Quick search…**): search for `"seal-in"`, `"timer"`, or a glossary term/note. Confirm instant filtering across lessons, glossary, tools, and notes, and pressing Enter jumps directly to the match.
2. **Study Marks & Bookmarks (Phase E.1).** On **5.2 Learn**, right-click a paragraph and test **Mark “I'm confused here”**, **Highlight this paragraph**, and **Bookmark this page** (`Ctrl+D`). Confirm inline markers appear, `My notes` shows the bookmark badge `🔖` and filter chips, and `Go ▸ My notes` lists all marks.
3. **5-Minute Daily Review & SM-2 Flashcards (Phase E.4).** Open **5.2 ▸ Review**, rate 1–2 flashcards (`Again` / `Good`), then open **Go ▸ My progress** (confirm the **5-Minute Daily Review** banner appears) and click **Start 5-Minute Daily Review…** (or **Go ▸ 5-Minute Daily Review…**).
4. **Reading Themes & Comfort (Phase E.6).** Try **View ▸ Reading theme** (**Light**, **Warm Sepia**, **Dark**, **High Contrast**), plus **Comfortable reading width (70 ch)** and **Dyslexia-friendly line spacing**. Sign out and back in: confirm your theme and comfort settings persist.
5. **Structured Zero-PII AI Tutor (Phase E.3).** Open **5.2 ▸ Ask the AI (optional)** (`Ctrl+8`). Click a one-click study action (e.g., **Explain another way**, **Socratic hint**, **Quick concept check**), expand **Preview exact non-PII text & cost estimate before sending**, and verify zero learner PII appears. Also test clicking **Ask AI to explain this error** on a missed quiz question.
6. **Study Guide & Portfolio / Certificate Exports (Phases E.5 & H.3).**
   - **File ▸ Export My Study Guide…** — export a personalized PDF or Markdown study guide.
   - **File ▸ Export Portfolio & Certificate…** — export a replayable HTML/Markdown work portfolio and a cryptographically signed landscape PDF completion certificate.
7. **Auto-Sync Backup Folder & Keyboard Shortcuts (Phase E.6).**
   - Press `?` (or **Help ▸ Keyboard shortcuts…**) to open the shortcuts cheat sheet.
   - **Learner ▸ Auto-sync backup folder…** — point to a test folder, make an edit/note, and verify `.bak1` appears automatically.
8. **Instructor Suite & Integrations (`Help ▸ For instructors`, Phases F & G).**
   - **Instructor Dashboard (Batch Grade & Heatmap)…** — verify batch PDF/ResultLine verification, Canvas/D2L/Blackboard CSV export, and Class Heatmap.
   - **Course Pack Builder…** — create a `.coursepack`, then load it via **Learner ▸ Load a course pack…** and verify the **Class** tab appears with announcements/schedule.
   - **Export syllabus & outcome alignment…** — generate an adoption packet.
   - **Export review deck for Gamify+…** — save a `plc-gamify-deck.json` deck.
   - **Campus lab & institutional access codes…** (also **Learner ▸ Redeem an access code…**) — inspect lab settings & offline access-code dialog.
9. **Protocol Activation (`plusbook-plc://`, Phase G.1).** Run `manual-test\PLCPlus.exe plusbook-plc://item/plc.m5.seal-in?tab=exercise` while PLC+ is already running and confirm it activates the existing window and jumps directly to 5.2 Exercise.
10. **About & `1280 × 720` sanity.** Open **Help ▸ About PLC+…** and confirm version **3.0.0** / **LearningCore 3.0.0** and clean fit at `1280 × 720`.

---

## Hand-test 22 — LearningCore 2.0.0 pilot (Phase C shared shell controls & About), 2026-12-07

**On `learningcore-2.0-pilot`**, `manual-test\PLCPlus.exe` (version **2.0.0**, on **Learning Core 2.0.0**, replacing ~2,600 lines of duplicated local shell code across `MarkdownView`, `QuizView`, `Reader`, `ReviewParts`, `TextbookDialogs`, `NotesPanel`, and `AboutWindow`). Use a test learner.

1. **Lessons, callouts & widgets (`MarkdownView`).** Open **5.2** and **10.1** on **Learn**, **Reference**, and **Review**. Confirm tables, bold+code formatting, ladder/ST diagrams, `[[see-example]]` buttons, and dotted glossary key-term links render cleanly and click through to the Glossary.
2. **Glossary & Back button (`GlossaryPanel`).** Click a dotted key term in **5.2**, verify the Glossary opens to that term with **Used in** links, and click **← Back** to confirm you return to **5.2**.
3. **Read Aloud & voice settings (`Reader` + `ReaderSettingsWindow`).** Click **🔊 Read** on **5.2** (confirm ladder symbols are spoken in words, Pause/Go on/Stop work cleanly), and open **View ▸ Reader voice and speed…** (confirm PLC+'s seal-in sample sentence plays cleanly).
4. **Quizzes & Question Feedback link (`QuizView`).** Open a module check (e.g., **5.6**), verify questions grade cleanly, find-the-fault machines still run, and clicking *"Think this question has an error? Send feedback…"* opens the **Feedback** tab pre-filled with that question's ID when technical details are ticked.
5. **My notes & Ask the AI (`NotesPanel` + `NoteDialog`).** Right-click a paragraph in **5.2** ▸ **Add a note to this paragraph…**, confirm the `✎` marker appears and clicking it highlights the note on **My notes** with `▶ The note you went to`. Verify **Ask the AI (optional)** tab opens cleanly and **My notes** in the left path searches across items.
6. **Help ▸ About (`PlusBookAboutWindow`).** Open **Help ▸ About PLC+…** (both from the start screen and main window): verify version + LearningCore `2.0.0`, Dr. Ron Eaglin's photo/tagline, links, and `1280 × 720` fit.

---

## Hand-test 21 — LearningCore 1.42.0 pilot (Phases A & B: fast start, splash, Feedback tab with opt-in diagnostics, What's new), 2026-12-06

**On `learningcore-1.42-pilot`**, `manual-test\PLCPlus.exe` (version **2.0.0**, on **Learning Core 1.42.0**, built with automatic ReadyToRun from `Eaglin.Learning.Wpf.props`). Use a test learner.

1. **Splash screen & startup feel (W.15 + W.17).** Double-click `manual-test\PLCPlus.exe`. Does the steel-blue **PLC+** splash screen (ladder-rung icon, *"Loading the book…"*, *"Created by Dr. Ron Eaglin / SoftwarePlus.ai"*, and *"a PlusBook"* lockup) appear immediately and disappear smoothly as soon as the main window paints?
2. **Double-click guard (`StartupGuard`).** Close PLC+, then quickly double-click `manual-test\PLCPlus.exe` twice in a row before the main window opens. Does only one copy open (bringing the first copy forward rather than stacking two windows)?
3. **Glossary responsiveness (B.1 lazy `GlossaryUsedIn`).** Sign in and open **Go ▸ Glossary** (or click a dotted key term in any lesson, e.g. 5.2). Does the glossary open briskly, list all key terms, and jump cleanly via **Used in** buttons?
4. **Dedicated Feedback tab & opt-in technical details (W.16+, Decision D5).** Open item **5.2**, switch to **Exercise**, then open the new **Feedback** tab (after **Print**, or **Go ▸ Feedback tab**).
   - Verify **About this page (5.2)** is checked and **Include technical details to help reproduce this issue** is **unchecked by default**.
   - Click **Send feedback…** (don't submit): verify the browser URL includes `program=plcplus`, `version=...`, `&module=5.2`, `&item=...`, and `&tab=Exercise`, with **no** `&diag=`.
   - Now check **Include technical details to help reproduce this issue**: does the inline preview box appear showing exact non-personal details (Program/Version/Core, Page, Item ID, Tab, Exercise template, Window/DPI) with **zero** learner name, PIN, notes, or progress? Try **Copy technical details**, and verify **Send feedback…** appends compact `&diag=`.
   - Click **What we changed from your feedback…**: does it open `softwareplus.ai/feedback/changes/?program=plcplus`?
   - Press **F1** on the Feedback tab: does the Help panel describe the Feedback tab accurately?
5. **What's new dialog (B.6).** Open **Help ▸ What's new…**: does the dialog open centered, fit cleanly inside `1280 × 720`, show the *"What we changed from your feedback…"* link, and close cleanly on **Esc**?
6. **Core regression sanity (Phase A 1.41.0).** Open **5.2 ▸ Print** (verify readable preview + Print/Save as text), generate a **Hand in a report** PDF and verify it under **File ▸ Check a report**, and test **1280 × 720** window resizing.

---

## Hand-test 20 — modules 9, 10 and 12 (plan RR.9–RR.14), 2026-12-01

**On `main`**, `manual-test\PLCPlus.exe` (rebuilt 2026-12-01, version **2.0.0** — the Store package's code, on Learning Core 1.40.1). Use a test learner. Every module
is now written: nothing in the path says In development.

1. **The path.** Modules 9, 10 and 12 open with their items; their first pages show the courses their outcomes meet, now with a fifth
   column, **ETS1540**, and some rows marked *partly*. Does the mapping look fair for the course you teach?
2. **9.1 and 9.2 (signals and scaling).** Example: move the pressure slider, read the raw count in the machine's words, press **Break the
   wire**. Exercise 9.2: type **Level** into an SCP box's OUT — is it declared as a REAL (status line)? Open the supply valve to move the tank.
3. **9.5 (PID).** Example: watch the water bath's trend for a minute, then lift the lid; choose *P only* and see it settle short. Is the trend
   readable (lines, legend, the 120 s span)? Exercise: add a PID box (Box ▾ ▸ Analog and PID ▸ PID): is its instance named **Loop1**? Do the
   live P, I, E and CV in the box help?
4. **10.1 (Structured Text).** Exercise: type the mixer's lines in the box. Misspell a tag: the problem names its line; click it — does the
   cursor go there? Then **Start again ▾ ▸ The program this exercise starts with**, and press **Ctrl+Z** in the box: does your text come back?
   (The UX review's one possible loss of work.) Try `==` or `&&` on purpose: are the messages helpful?
5. **10.1 Example.** The fan's Structured Text with values beside its lines, and *The same in ladder* in Program to compare.
6. **10.3, 10.4, 10.5.** The hand dryer's *A common mistake* (the fan never stops); 10.4's loop starting at 0 faults with its line;
   10.5's PumpControl block — write it, check it (one test fails pump 2's motor).
7. **9.6 (tuning).** The dryer's four tunings, then retune the oven. Is it clear what to change, and is waiting up to a minute per run
   acceptable with Check then Replay?
8. **12.3 (safety).** Reset now acts when it is **let go**. Tick **Short channel B** under the guard and open the guard: do the guard's
   words show the channels disagreeing? Is the item responsible about what belongs in a safety relay?
9. **12.4 (drive).** Trip on overload, clear it, Fault reset, Start. 12.1: the HMI message, including 3 *Failed: no running feedback*.
10. **Looks.** At 1280 × 720 (or the window made small): the ST editor with Problems below it; wide machines (the panel widens up to
    665 px); contrast of white text on the warm oven and on the red FAULT and alarm panels; focus visible on the new sliders and toggles.

---

## Hand-test 19 — the readiness round: the free Tools, the window rules W.8–W.14, the outcome map (plan RR, 13.17, W.8–W.14), 2026-12-01

**On `main`**, `manual-test\PLCPlus.exe` (rebuilt 2026-12-01 as version **1.2.0**, on Learning Core 1.40.0, with the command at the top).
Use a test learner (New learner with any name and PIN; Learner files ▸ Remove takes it off again). No Store package yet: this round
decides whether the book is ready for one.

1. **The Tools without signing in (D8).** On the start screen open **Course Tools (no login required)**: five buttons — Ladder editor,
   Number converter, Truth table and rung, Ohm's law and circuits, Check a report (for instructors). Open each: does each open in a window of
   its own, say what it is for, and close with Esc? Is anything on them unclear to a first-time user?
2. **The free ladder editor.** Choose a machine (the motor station is chosen first; try the traffic light and the tank too). Build a
   seal-in (click the contact, type Start, Enter …) and hold Start: does the motor run? There is no Check and no task. **Start again ▾**
   offers the machine's working program to copy. Choose another machine and come back: your program is still there. Close the window
   with a changed program: it asks first. **Save the program as…** and **Save as a picture…** save files where you choose.
3. **The other tools.** Number converter: 8 bits, 16 bits and BCD, clicking bits and typing a decimal number (in BCD, 1234 sets the digits 1 2 3 4). Truth table: type
   `(Start OR Motor) AND NOT Stop`, press Show, switch the inputs; type something wrong (`A AND (B`) — is the message helpful? Ohm's law:
   one resistor, series, parallel, AC and DC.
4. **Tools inside the book.** Sign in. **PlusBook Tools** at the top of the path now ends with **⚒ Tools**: the Tools page lists the
   five with a button each; **Go ▸ Tools** opens it too. Open the ladder editor, change its program, then **Learner ▸ Switch learner**:
   it asks about the program before the next learner comes.
5. **Hide menu (W.8) and Fold the modules (W.11).** The lavender **◂ Hide menu** bar at the top of the path hides it; the page takes the
   room and a lavender **Menu (F2)** strip stays at the left edge; press it (or F2) to bring the path back. With both menu and help
   hidden, the item has the whole window. Switch learner and sign in again: still hidden? The green block's button now says **Fold the
   modules** (and Go ▸ Fold the modules): PlusBook Tools and every module fold to one row.
6. **Ask the AI (optional) on its own tab (W.9).** Open 5.2: after **My notes** is a tab **Ask the AI (optional)** (Ctrl+8). Without an AI
   key it says PLC+ works fully without it, with AI settings…. With a key: the question box is a paragraph high (Shift+Enter starts a new
   line; Enter asks); Save to my notes puts the answer on My notes, marked as the AI's. AI ▸ Ask the AI about this item opens this tab.
7. **Send feedback about this page (W.10).** On 5.2's My notes tab, beside Write a note: **Send feedback about this page**, with **Say
   which page: 5.2 …** ticked. Press **Send feedback…**: the form opens in your browser; its address ends `&module=5.2`. (Close it
   without sending.) Untick the box: the address has no module. Help ▸ Send feedback is the whole book's, as before.
8. **The Print tab (W.12).** On 5.2, the last tab is **Print** (Ctrl+9): Module 5 as text — its outcomes and the courses they meet, every
   lesson, each item's examples and machine, each exercise as it is set (never its answer), the Reference pages; the module check is left
   out. **Print this module…** to Microsoft Print to PDF: does the PDF read well? **Save as text…** too. Module 9 (in development) has no items
   yet, so it has nothing to print; its page says it is in development.
9. **The courses each module's outcomes meet (W.13, D9).** Open Module 6's first page (choose Module 6 in the path): under *What you will
   be able to do*, **The courses these outcomes meet** has a column for each course its outcomes meet (ETS1542C (with lab), ETS2542C,
   ETS1542 (lecture), ETS2544C) and a row per outcome. Is the mapping right for the course you know? (`docs/OUTCOMES.md` has it all,
   with the gaps left to the course.) Modules 9, 10 and 12 show what they will meet.
10. **1280 × 720 (W.14).** If you can, set the display to 1920 × 1080 at 150 % (or 1366 × 768): the window, About, Check a report and
    each tool fit on the screen with nothing cut off; a pop-out kept from a bigger screen comes back on this one. A narrow window folds
    help, then the path; F1 and the Menu strip bring them back.
11. **Everything else as before.** A lesson, an Example machine, an Exercise with Check my program, a module check's questions, a report
    (Hand in a report ▸ save a PDF), My notes, the Glossary and Read aloud all work as in rounds 12–18.

## Hand-test 18 — the window's room, In development and Send feedback (plan W.1–W.7, F.1), 2026-11-23

**On `main`**, `manual-test\PLCPlus.exe` (rebuilt 2026-11-23 as version 1.1.0, the Store update, with the command at the top). Use a test folder of learners, as in
hand-test 12, or make a new learner and remove it afterwards.

1. **The start screen (W.5).** Four sections: Who is learning? (green), Course Tools (no login required) (amber), Learner files
   (lavender), all three folded, and Help and information (blue) open at the bottom. Choose each section's name: does it open and
   fold? Are the colours easy to tell apart, and the buttons clear?
2. **About PlusBooks and Send feedback (W.5, F.1).** In Help and information, the softwareplus.ai/plusbooks link opens the PlusBooks
   page. **Send feedback…** opens the feedback form in your browser: does it name PLC+ and version 1.1.0? (Close it without sending.)
   Testing guide (for instructors) still opens the testing guide.
3. **Signing in.** Open Who is learning?, choose a learner, type the PIN, Open. Then Learner ▸ Switch learner: the start screen
   comes back with Who is learning? already open, so you can choose a name straight away.
4. **PlusBook Tools (W.2).** The path starts with **+ PlusBook Tools**; the arrow opens My progress, Hand in a report, My notes and
   the Glossary. Choosing the name PlusBook Tools opens My progress. Go ▸ Hand in a report (Ctrl+Shift+R) opens it there too. On a
   module check's Learn page (e.g. 1.5), the last paragraph says Hand in a report is "in PlusBook Tools, at the top of the path".
5. **Collapse Menu (W.1).** Press Collapse Menu (in the green block under the path): PlusBook Tools and every module fold to one row
   each. Press Next (Ctrl+Shift+PgDn) or choose an item from My progress: only that item's module opens. Fold the module of the item
   on screen with its arrow: the item stays on screen.
6. **PlusBook Learning (W.3).** Under the path, the green block titled PlusBook Learning holds the totals, your time, the key, Collapse
   Menu and Course Links…. Choose the title: the block folds down and the path gets taller. Switch learner and sign in again: is it
   still folded? Open it again.
7. **Help hides to the right (W.4).** Press the light blue **Hide help ▸** bar at the top of help: help goes, the page widens, and a
   narrow light blue **Help (F1)** strip stays at the right edge. Press the strip (or F1): help comes back. Hide it, Switch learner,
   sign in again: still hidden?
8. **The machines still have their room (W.4).** Open 5.1 and its Exercise tab: help steps aside by itself (the status line says
   so, and the strip shows). Build a rung in the ladder editor, press ⤢ Pop out (top) and the workspace's Pop out: the program and
   machine open in their own window; Close (or Esc) brings them back. F1 still shows and hides help.
9. **In development (W.6).** Modules 9, 10 and 12 say **In development** in the path (mark –). Choose Module 9: the page says In
   development, the status line says which item to carry on with, and help says "This screen: a module in development". My progress
   lists them as In development.
10. **Everything else as before.** A lesson, an Example machine, a quiz, a report (Hand in a report ▸ save a PDF), My notes and the
    Glossary all work as in rounds 12–17.

## Hand-test 17 — the examples on the Example tab, with circuits drawn (plan 13.15), 2026-11-17

**On `main`**, `manual-test\PLCPlus.exe` (rebuild it with the command at the top), with a test folder of learners as in hand-test 12.

1. **1.1 Voltage, current and resistance.** Under the worked example, the Learn page has a button "▶ Try it on the Example tab: Ohm's
   law on a relay coil". Press it: the Example tab opens with the circuit drawn, a battery at 24 V and the 480 Ω coil, 50 mA and
   1.2 W. Move the voltage to 48 V and the resistance to 10 Ω: do the arrow, the green wires and the resistor's orange glow follow?
   Tick Open the switch: no current, thin dark wires, "Switch: OPEN". Is the circuit the size you wanted?
2. **1.2 Series and parallel.** The item's tab says **Examples (2)**; Example 1 and Example 2 are tabs at the top. Example 1 starts
   at the worked example (200 Ω, 400 Ω: 40 mA, 8 V and 16 V). Example 2 is the three pilot lights and the coil (125 mA). Tick Open on
   Light2: only its branch stops, the total drops to 100 mA. Do the Learn page's two buttons each open their own example?
3. **2.4 Truth tables.** Example 1 draws (A OR B) AND NOT C as a rung: switch A, then C, and watch power along it. Example 2, XOR, is
   drawn as its two paths. Is the rung clear to a beginner, or would gates be better?
4. **Every other item** with a Try it (modules 2–8 and 11): the Learn page has the button where the example was, and the Example tab
   has it with its words. An item that also has a machine (most of modules 3–8 and 11) has it as the last Example, and the Example tab
   opens on the machine, as the Learn page says. Are any titles wrong?
5. 🔊 Read aloud on an Example reads its words; Pop out takes it to its own window.

## Hand-test 16 — the Read link and interactive examples (plan 13.13, 13.14), 2026-11-17

On `main`, `manual-test\PLCPlus.exe`.

1. **Read link.** Open any item's Learn tab: just right of the title, **🔊 Read**. Click it: the page is read aloud (the part being read in
   amber) and the link says ⏸ Pause; click to pause (▶ Go on), again to go on. The Reader does not say "Read".
2. **Live ladder.** 6.1, Learn: "▶ Try it: An on-delay timer". Hold **Go** (or tick keep pressed): ET counts in Inside the PLC, Done lights
   at 3 s; let go early and ET goes back to 0. Pause, Step one scan, Reset. Keyboard only: Tab to Go and hold the Space bar.
3. **Numbers, logic, circuits.** 2.1 (bits: click them, type 200 and Enter), 2.2 (BCD: make a group 1010), 2.3 (switch A and B), 1.1
   (Ohm's law sliders), 1.2 (series and parallel).
4. Go through a few more items in each module: is each example worth having where it is, and do its words say what to try?

Tell me which examples to keep, move or drop, and any concept that needs one.

---

## Hand-test 15 — Pop out for every tab (plan 13.11), 2026-11-15

**On `main`** (merged from `my-notes` 2026-11-17), `manual-test\PLCPlus.exe`.

1. Open 5.2, Learn. Press **⤢ Pop out** (above the tabs, beside Read aloud): the lesson fills the screen, with 5.2's name, "Learn",
   🔊 Read aloud and Close at the top. Read aloud works there (the amber mark follows); Esc stops reading, Esc again closes it.
2. Pop out Review: flashcards and the self-test work full size. Laboratory, Reference and My notes the same (type a note, press Esc in
   the box: the window stays; Close).
3. On the Example and Exercise tabs, ⤢ Pop out (or the machine's own Pop out) gives the program and machine full size.
4. In a popped-out Learn, click a key term: the tab goes back and the Glossary opens. Click a ✎: back, on My notes.
5. View ▸ Pop out this tab, and Ctrl+Shift+O (press it again in the pop-out to put it back).

6. **The size is remembered.** The first pop-out fills the screen. Restore it (the middle button at the top right), make it the size
   you like, put it back, and pop out another tab, or the Example's machine: it opens at that size and place. Close PLC+, open it
   again, pop out: the same size. Maximize one: the next one is maximized.

---

## Hand-test 14 — Review, In this item, the Glossary and the Reader (plan 13.9), 2026-11-15

**On `main`** (merged from `my-notes` 2026-11-17), `manual-test\PLCPlus.exe`, with test learners as in hand-test 12. The content is an example:
module 5 has takeaways and key terms, 5.1 and 5.2 have self-tests, and the glossary has 34 terms for modules 1–5.

1. **In this item.** Open 5.2: above the lesson, the objective, about 40 minutes, and the key terms as buttons. Point at one: its
   meaning. Click it: the Glossary opens at that term (marked ▶).
2. **Key terms in the lesson.** The first "seal-in circuit" and "normally closed" have a dotted underline; point at them, click one.
   Is the underline enough, or too much? (Items without a `terms` list mark every glossary term: open 2.2 to compare.)
3. **Review** (Ctrl+5): the takeaways, the key terms, the flashcards (click a card to turn it; Next, Shuffle), the self-test (answer,
   Check my answers: each answer says why; it does not change your progress). 5.3 has takeaways but no self-test: it says so.
4. **The Glossary** (Go ▸ Glossary, Ctrl+Shift+G, or the path): A to Z, Find a term, a "Used in" button opens that item.
5. **Read aloud** on Learn: 🔊 Read aloud. The paragraph being read turns amber; ⏸ Pause, ▶ Go on, ■ Stop. Right-click a paragraph ▸
   Read aloud from here. Change tab or item: it stops. On the Example tab it says which tabs it reads.
6. **Voices.** Under the reading buttons: "Reader voice: … · Change voice…". Click Change voice… (or View ▸ Reader voice and speed…):
   the Windows voices on this computer, Hear it, a speed. **Choose a Google voice…** opens AI Manager's voice chooser (by language
   and kind, with prices, Hear it); pick one, Save, and read a page: it asks first, with the cost. (Without a Google voice key the
   button says Set up Google voices… and opens AI settings.) Is a Windows voice good enough for students? Tables are read too: open 5.1's Reference and read it — the column names, then each row (in amber); ladder pictures rung by rung. A table of values (2.1's binary and hex, a truth table) is read by its title only.

Answered 2026-11-15: the Windows voice first, with the choice to change (Google may cost); In this item only on Learn; tables read.

---

## Hand-test 13 — the notes tab, Ask the AI, the Laboratory tab, my course's links (plan 13.3–13.6), 2026-11-15

**On `main`** (merged from `my-notes` 2026-11-17). The build is **`manual-test\PLCPlus.exe`**; use a test folder of learners as in hand-test 12:
`$env:PLCPLUS_DATA = "$env:TEMP\plcplus-notes-test"; .\manual-test\PLCPlus.exe`.

1. **The ✎ after a paragraph.** Open 5.2. Right-click the paragraph "The motor station has a Start button…" ▸ Add a note to this
   paragraph…: a small window shows the paragraph's words. Type a note, Add note (or Ctrl+Enter). The paragraph ends with a ✎;
   point at it to read the note. Is it enough to notice? Is the lesson's width what you wanted?
2. **The My notes tab** (Ctrl+6, the last tab, "My notes (n)"). Click the ✎ in the lesson: the tab opens with that note marked ▶.
   Show takes you back to the paragraph. Write a note in Write a note: it goes on the item.
3. **Leaving.** Type in Write a note, go to the Learn tab and back: your words are still in the box. Then click another item: the status line says the note was kept. Next ▸ from the My notes tab stays
   on the My notes tab (to read your notes item by item).
4. **Ask the AI, not set up.** On a computer (or Windows account) with no AI key: Ask the AI says what a key is and where to get one;
   AI settings… opens AI Manager's settings. Everything else works.
5. **Ask the AI.** With a key: type a question about 5.2 and press Enter. The answer comes in a few seconds, with "Answer by …,
   check it against the lesson". **Save to my notes**: it is listed as "You asked the AI: …", marked as the AI's answer.
   Ask another and **Discard** it: nothing is kept. AI ▸ What the AI has cost… lists them.
6. **An answer waiting.** Ask, and before saving go to another item and back: the answer is still waiting. Is the answer the right
   length and level for a student? Should the AI be allowed to help with an exercise (now it explains, it does not give the program)?
7. **The Laboratory tab.** 5.2 and 6.1 have an example lab (time, equipment, safety, what to do, what to show). Other items say
   "Laboratory exercises can be added here" and by whom. Is this the shape for the instructors' real labs? Right-click a paragraph of the lab: notes work there too.
8. **My course's links.** At the top of the path, My course's links…: type `reaglin.github.io/EGN3214/` as the course's text and
   your LMS course's address; Save. The buttons 📘 Course website and 🎓 Course in the LMS open them in your browser (Go ▸ too).
   Type words instead of an address: it says what to do.

Tell me what to change, and whether the AI should be on or off by default for a class (now: on wherever a key is set up).

---

## Hand-test 12 — My notes, and PLC+ on the shared Learning Core (plan 13.1, 13.2), 2026-11-15

**On `main`** (the branch `my-notes` was merged 2026-11-17). Its build is in **`manual-test\PLCPlus.exe`**, rebuilt with the command above.

**Use a test folder of learners**, so your real learners are not opened by a version that is not released:
in PowerShell, `$env:PLCPLUS_DATA = "$env:TEMP\plcplus-notes-test"; .\manual-test\PLCPlus.exe`, then press New learner.
(A learner's file with notes, opened later in PLC+ 1.0, would lose the notes when 1.0 saves it: 1.0 does not know them. From
Learning Core 1.3.0 on, a version keeps what a newer one wrote.)

1. **Reports read as before (13.1).** Complete one reading, then Hand in a report ▸ Save the PDF report. The PDF says "Submission
   point", "Program evidence", "Tests, from the best attempt", "pass"/"FAIL" as 1.0's do; File ▸ Check a report says it is genuine.
2. **A note on a paragraph.** Open 5.2 The seal-in. Right-click the paragraph "The motor station has a Start button…" ▸ Add a note
   to this paragraph… My notes opens on the right with "New note on the paragraph: “The motor station…”". Type a note, press
   **Add note** (or Ctrl+Enter). The paragraph now has a bar on its left; hover it to read the note. The path says "✎ 1 note".
3. **A note on the item / on a tab.** Type a note in the box without right-clicking: it goes on the item. On the Exercise tab the box
   says "New note on 5.2's Exercise tab". Right-click a paragraph on the Reference tab ▸ Add a note to this page…
4. **Show, Edit, Delete.** On a note: Show selects its paragraph; Edit, change the words, Save (or Esc to cancel; emptying the box
   deletes it); Delete asks first.
5. **Nothing lost.** Start typing a note, then click another item in the path: the status line says the note was added. Type
   another, then Learner ▸ Switch learner and sign in again: it is there.
6. **My notes page** (in the path under Hand in a report, or Go ▸ My notes, Ctrl+Shift+N): every note, newest first. Type a word in
   Find in my notes: the notes with it (in the note or in the paragraph it is on). Open goes to the note, selects its paragraph, and
   outlines the note on the right.
7. **Private and kept.** Close PLC+ and open it again: the notes are there. Back up, then Add learner from file on the backup copy in
   another test folder: the notes come too. Notes never appear in a report.
8. **The pane.** ✎ My notes hides and shows it; PLC+ remembers your choice for you. With the machine on the Exercise tab, is the
   pane too narrow or in the way?

Tell me: is this how a student would want to take notes in the book? What is missing (highlights, a study-guide PDF of my notes,
notes shared with a classmate are the next items in Learning Core's plan)?

---

## Hand-test 11 — the Store package, the icon and the pages on softwareplus.ai (plan 12.1–12.10), 2026-11-05

Before the submission (needs nothing from Partner Center):

1. **The icon.** Open `store\images\asset-contact-sheet.png`: one rung of ladder logic in white on steel blue, the amber "+" as its
   coil, "PLC+" under it on the larger tiles. Is it the mark you want? (The 16 and 32 px ones are the taskbar's.) The exe in
   `manual-test\` has it too: look at its title bar and the taskbar.
2. **The pages.** Open https://softwareplus.ai/plcplus/testing/ and https://softwareplus.ai/plcplus/privacy/ (and the program's page,
   softwareplus.ai/plcplus/). Read the testing guide as an instructor would: is anything missing, wrong, or more than they need?
3. **About** (Help ▸ About PLC+): the testing guide and privacy links open those pages. There is no Store line yet; it appears once the
   Store ID is in the program.
4. **WACK.** In the repository folder: `.\packaging\run-wack.ps1` (it asks for administrator rights; leave the computer alone for a
   few minutes). Expected: overall PASS, 23 of 24 (Blocked executables is the usual one). Send the summary.
5. **Partner Center ▸ PLC+ ▸ Product identity:** send me the **Package/Identity/Name** and the **Store ID**. I rebuild the package with
   them (`docs/release/STORE-SUBMISSION.md` §3), and you submit it with §9: **hidden, direct link only**.

After it is live (installed from the Store link):

6. It opens; the Start menu and taskbar show the icon; the start screen's folder is `C:\ProgramData\PLCPlus\Learners`, and your
   learners from the hand-test exe are there (it is the same folder).
7. About shows the Store line; it opens the Store page. Help ▸ Check for a new version says you have the latest version (1.0.0).
8. **Uninstall keeps the learners.** Make a test learner in the Store copy, uninstall PLC+ (Settings ▸ Apps), and look in
   `C:\ProgramData\PLCPlus\Learners`: the file must still be there. (If Windows had redirected the folder into the package, it would be
   gone, and the privacy page, the testing guide and `LAB-INSTALL.md` would need changing.) Install it again from the link.
9. **A lab computer** (12.4): the four steps at the end of `docs/release/LAB-INSTALL.md` (two Windows accounts, one folder).

---

## Round 2026-11 — usability, the release gate (plan 11.2), 2026-11-05

Build: `manual-test\PLCPlus.exe` (made 2026-11-05, version 1.0.0). Close any copy that is open first.
Record each step as ✅ / ❌ with a note; ❌ and notes go back into docs/DEVELOPMENT-PLAN.md. This is the whole program as the
instructors will get it; hand-tests 4–10 below go step by step through each part.

### A. First start, as a new user
A1. Start it. Does the first screen say what PLC+ is for and what to do first? (Expected: "Learn PLC programming step by step, with
    simulated machines…"; **Who is learning?**; on the right, what each thing means, and a part for **Instructors**.)
A2. **New learner…**: a name and a PIN; the recovery code (write it down, tick the box, **Start learning**). Expected: My progress or
    module 1's first page, and a status line that says where to start.
A3. Do **1.1**: read the Learn tab, then **Exercise (questions)**; answer, **Check my answers**. Expected: ✓ or ✗ on each, why, and 1.1 ✓.
A4. Do **5.2**: the Example first (a pump), then your own program on the Exercise tab; **Pop out** it, finish it there,
    **Check my program**, **Close**. Expected: every test passes; 5.2 ✓; your program is the same in both places.
A5. Back up (top right), then **Hand in a report** for module 1 (finish 1.2–1.5 and its check first, or make it marked Incomplete).
    Expected: a PDF to save, the result line, and the report in **Reports you have made**.
At each step: could you tell what to do next without knowing the program?

### B. This round's fixes (plan 10.6, 10.7, 11.1)
B1. Answer a module check twice from two learners: the options come in a different order for each, the same each time for one learner.
B2. Pop out an exercise and leave PLC+ alone past the lock time (Settings): the pop-out closes and the start screen shows.
B3. In the pop-out, press Esc: it closes and puts the machine back. The main window cannot be clicked while it is open.
B4. 7.1's thumbwheel: type letters and press Enter (the status line says what to type); the Up and Down keys step it.
B5. **Help ▸ Testing guide and feedback (for instructors)…** opens softwareplus.ai/plcplus/testing (the page comes with phase 12).
B6. The start screen: **Help on the web**, **Testing guide (for instructors)**, **Check for a new version…**, **About PLC+…**.
B7. Nothing says "preview" or "outline": the window title is **PLC+**; About says **Version 1.0.0**; a module 9 page says "Coming in a
    later version of PLC+".

### C. Every screen (USABILITY-CHECKLIST.md 1–4)
For each: the start screen, New learner, Forgot my PIN, Settings, Add learner from file, Remove; My progress, a module's first page, an
item's Learn / Example / Exercise / Reference tabs, Questions, a find-the-fault question, the Pop out window; Hand in a report, My
details for reports, Check a report (for instructors); Back up my progress, Change my PIN, About. Hover every control: a tooltip?
Disabled ones (Open with no PIN, I have read this when complete, Step one scan while running, Undo with nothing to undo) say why?
**F1** shows help about this screen? An empty list says what to do? A wrong value says why?

### D. Same as every program (checklist 5–6)
D1. Change My program, then Switch learner or close PLC+: is it kept? (PLC+ saves as you go; answers to questions not yet checked are not kept.)
D2. Help menu: Help for this screen (F1) · Help on the web · Testing guide and feedback · Check for a new version… · About PLC+….
D3. About: version 1.0.0; the links (page, testing guide, privacy, all programs) open. The Store link comes once Partner Center gives
    the Store ID (phase 12).
D4. Check for a new version (hand-test copy): it says it cannot check the Store yet.

### E. Look (checklist 7)
At 150 % scaling (View ▸ Larger text, and Windows display scaling) and the smallest window: anything cut off, hard to read, or colour-only?
The numeric display's orange digits on black; the path's marks on the selected row; the machine panel beside the rungs at 1100 px wide.

---

## Hand-test 10 — modules 6, 7, 8 and 11, the new machine parts, and Pop out (plan 10.1–10.8), 2026-11-05

| # | Do this | You should see |
|---|---|---|
| 10.1 | Sign in. Look at the path | Modules 1–8 and 11 say **first draft**; 9, 10 and 12 "coming later"; "of 50 items" |
| 10.2 | **6.1**: the Example (a conveyor with a warning horn), then the Exercise (the traffic light) | The horn sounds 3 s before the belt starts. The Example says it is a machine like the exercise's, not the same one |
| 10.3 | **6.3 Retentive timing**, Example (a bake oven): turn Bake On, open the door part-way through, shut it | The heater stops while the door is open, the baking time so far is kept, and it carries on when the door is shut; Done after 8 s in all; **Clear** sets it back to 0 |
| 10.4 | **7.1**, Example: press **+** and **−** on the thumbwheel, type a number in its box and press Enter | The number changes; the rungs use it at once. A display shows numbers in lit digits |
| 10.5 | **8.1**, Example (a transfer arm): press Start | The gripper and the arm move one after another, each cylinder's rod sliding out and back; the steps light on the rungs in order |
| 10.6 | **11.4**, Exercise | My program starts as the exercise gives it (a double coil); the status line says to fix or finish it. Fix it and **Check my program** |
| 10.7 | **11.2**, a find-the-fault question | The note says the machine has a fault, "a wire or a device" |
| 10.8 | On any Example or Exercise, press **Pop out** | The program and the machine open in their own window, nearly as big as PLC+ (maximized if PLC+ is). Make it bigger or smaller. The main window cannot be used while it is open. **Close** (or close it) returns them as they were, still running |
| 10.9 | Pop out an exercise, change the program, put it back | The change is there; Check my program works in both places |
| 10.10 | Pop out, then leave PLC+ alone until it locks (Settings on the start screen: the lock time) | The pop-out closes and the start screen shows: nothing of yours is left on screen |

---

## Hand-test 9 — the lessons of modules 1 to 5, and the example machines (plan 9.1–9.7), 2026-11-05

Use a new learner (so nothing is complete yet). Read as a student would: note anything unclear, wrong, or that you would teach
differently. The instructors will review the same pages on the review site.

| # | Do this | You should see |
|---|---|---|
| 9.1 | Sign in. Look at the path | Modules 1 to 5 say **first draft**; "0 of 27 items". The status bar says to start with 1.1 |
| 9.2 | Open **1.1 Voltage, current and resistance**. Read the Learn tab, then the **Exercise** tab | Practice questions with **Check my answers**. A wrong answer shows the right one and why (practice). Passing them marks 1.1 ✓ |
| 9.3 | Read **1.4 Working safely: lockout/tagout** | The steps in order, and a plain statement that the page does not replace the lab's safety training. Is anything wrong for your lab? |
| 9.4 | **2.1 Binary and hexadecimal**, Exercise tab. Type `101101` for "Write 45 in binary", `0010 1101` too, then `2D` for a hex question, `0x2d`, and `2G` | Each right form is accepted (✓). `2G` says it is not a hexadecimal number and which digits to use. `2#1100_1010` in a question shows in a fixed-width font, without backquotes |
| 9.5 | **2.2 BCD**: type a BCD answer with and without spaces | Both accepted |
| 9.6 | **4.4 The scan cycle**, Example tab (a pump): **Pause**, tick **keep pressed** under Start, **Step one scan** | In one scan Pump turns on in rung 1 and rung 2 already lights PumpLight, as the page says |
| 9.7 | **4.6 Module check**: the two find-the-fault questions (an overheat alarm, a press guard) | Work each machine: the alarm never comes on when too hot; the press closes with the guard open. The right answers are the broken temperature-switch wire and the shorted guard switch |
| 9.8 | **5.1** to **5.5**: open each **Example** tab | Each runs a machine **like** the exercise's, not the same one: a two-hand press guard, a pump, a reversing conveyor motor, an overheat alarm, push on/push off. Choose *A common mistake* on each and see it go wrong |
| 9.9 | **5.3** Example (the reversing conveyor): *A common mistake*, press Forward, then Reverse | The motor says it was told to run **both ways at once**; with *Works*, Reverse does nothing until Stop |
| 9.10 | Pass a module's check (module 1 is quickest), then **Hand in a report** | The module's check is listed ready to hand in; its report shows the practice questions' items and the check |

---

## Hand-test 8 — reports: make one, hand it in, check it (plan 8.1–8.8), 2026-11-05

Use a learner with module 3 finished (hand-test 7.4 makes one), or finish it first.

| # | Do this | You should see |
|---|---|---|
| 8.1 | Sign in. Look at the path | A second row under My progress: **✉ Hand in a report**, "1 module check ready to hand in". My progress, Module checks: module 3 "● Complete: ready to hand in" |
| 8.2 | Choose **Hand in a report** (or Ctrl+Shift+R) | 1. the module checks and **Everything so far**, module 3 chosen; 2. the card: "✓ Complete: ready to hand in", your name, overall score, items, outcomes, time, "On the cover: your name, no class code"; the help on the right says the three steps |
| 8.3 | Press **Save the PDF report…** | First **My details for reports**: every box optional. Type a student ID, a course and the class code `7K3M-9QX2-4F2A-BD30` (try it in lower case, with spaces: it is accepted). Then **Continue** (Cancel says no report was made). A Save window follows, with the name `PLCPlus_<YourLastName>_Module3Check_<today>.pdf`: save it on the desktop |
| 8.4 | Look at section **3. Hand it in** | The report's ID and where it was saved; why not to save the PDF again; what the result line is, and the line starting `PLC1|`; **Copy the result line**, **Send to my instructor…**, **Show the file in its folder**. The report is listed under **Reports you have made**; the tree row now says ✓ report made |
| 8.5 | Open the PDF | Page 1: "PLC+ progress report", the green **Complete** box, your details, the report ID. Then the summary, the exercise detail with each item's tests, the outcomes, and **Verification** with a QR code. In a reader with a "Read aloud" or tag view, the headings and tables are read in order |
| 8.6 | Choose **Module 5 check** (not finished), press **Save the PDF report (marked Incomplete)…** | PLC+ asks first: **Make it, marked Incomplete** / Not now. Make it: the PDF says **Incomplete** in an amber box and lists what is missing. Any exercise you passed is shown as a picture of your program |
| 8.7 | Press **Send to my instructor…** | Your e-mail program opens with the result line in the message, and the folder with the PDF opens beside it, to drag it in. Nothing is sent until you press Send in your e-mail program (close it without sending) |
| 8.8 | **File ▸ Check a report (for instructors)…** Choose the module 3 PDF, paste its result line, type the class code, press **Check** | "✓ THE REPORT IS GENUINE … signed with your class code", what the report says, and "✓ THE RESULT LINE IS GENUINE" |
| 8.9 | Change one thing and check again: a digit of the score in the line; then open the PDF in Edge, add a comment or highlight, save it, and check that file | "✗ THE RESULT LINE DOES NOT CHECK OUT"; for the edited PDF "✗ THE REPORT WAS CHANGED", with what it said when it was made |
| 8.10 | **Switch learner**, then on the start screen press **Check a report (for instructors)…**, then **Make a new class code** | It works without signing in; a new code appears under the button, copied, with how to give it to a class; the class code box is not changed |

---

## Hand-test 7 — My progress, time, text size and Help (plan 7.1–7.7), 2026-11-05

| # | Do this | You should see |
|---|---|---|
| 7.1 | Sign in | Above the path: "N of 11 items complete · N of 2 modules" and "Time in PLC+: …"; the legend ★ ✓ ↺ ◐ ○ –; **My progress** as the first row of the path |
| 7.2 | Choose **My progress** (or Go ▸ My progress, Ctrl+Shift+Home) | So far (items, modules, outcomes, time); Review suggested; the two module checks with where you are; the path with each module's state and time; the outcomes. **Continue with …** opens the first item not done |
| 7.3 | Work for a few minutes on an item, then look again | The time goes up (only while you use the keyboard or mouse); the module's time on My progress too |
| 7.4 | Finish module 3 with one question of 3.5 wrong (5 of 6 passes) | Module 3 is ↺ in the tree ("review suggested"); My progress lists the outcome under Review suggested, with the question and what to read; 3.5 under Module checks is ● "Ready". Answer it right again: ★ mastered |
| 7.5 | **View ▸ Larger text** twice (or Ctrl++) | Everything grows; the status line says the size. Switch learner and sign in again: still larger. **Normal size** (Ctrl+0) puts it back. Another learner keeps their own size |
| 7.6 | **Help ▸ Help on the web** | softwareplus.ai/plcplus/help/ in your browser |
| 7.7 | **Help ▸ Check for a new version…** | "PLC+ is not on the Microsoft Store yet …" |
| 7.8 | On a module's first page, **Go ▸ Next item** (Ctrl+Shift+PgDn); on an item, **◂ Previous** | Next opens the module's first item; Previous goes to the item before (greyed on 1.1) |

---

## Hand-test 6 — learners and progress files (plan 6.1–6.10), 2026-11-05

PLC+ now opens on **Who is learning?** Each learner has a progress file in `C:\ProgramData\PLCPlus\Learners`, locked with
their PIN. The preview's progress (from hand-tests 4 and 5) is offered to the first learner you make. Have a USB stick or
your OneDrive folder ready for the backup steps.

| # | Do this | You should see |
|---|---|---|
| 6.1 | Open `manual-test\PLCPlus.exe` | **Who is learning?**, no learners yet, **New learner…** and **Add learner from file…**; at the bottom, where the files are kept (`C:\ProgramData\PLCPlus\Learners`, shared by everyone on this computer). The help on the right explains the PIN, backups and what the PIN protects |
| 6.2 | **New learner…**: your name, two different PINs, **Create** | "The two PINs are not the same …" in red. Type the same 4–6 digits twice. A box **Start with the progress from the PLC+ preview** says how many items; it is not ticked, so tick it (it is yours) |
| 6.3 | **Create** | **Your recovery code**: five groups of four. **Start learning** is greyed until you tick "I have written down or printed …". Try **Print…** and **Copy**. Close the window with ✕ before ticking: it asks whether you have kept the code |
| 6.4 | **Start learning** | The path with your preview progress (ticks as before; My program on 5.2 as you left it). Your name at the top right, with **⚠ Not backed up: Back up…**; the window title has your name |
| 6.5 | **Learner ▸ Switch learner** | "Before you go: back up your progress first?" Press **Not now**: the start screen, with "… saved and locked. Next learner: choose your name …", **nobody chosen** in the list, and your row saying "⚠ Not backed up yet" |
| 6.6 | **New learner…** "Test Student", PIN 1111 | No preview box this time. An empty path: nothing ticked, the module checks' questions blank, My program on 5.2 a fresh start (none of your work shows) |
| 6.7 | Switch learner; choose yourself; type a wrong PIN five times | "That PIN is not right. Try again (4 tries before a wait) …", then a wait of 30 seconds counting down, with **Open** greyed. After it, your right PIN opens your path |
| 6.8 | **Learner ▸ Back up my progress…** and save into `C:\ProgramData\PLCPlus\Learners` | Refused: "That is the folder PLC+ keeps everyone's progress in, so it is not a backup". Save to the USB stick or OneDrive instead: the top right says **✓ Backed up today at …** |
| 6.9 | Mark a reading read, then **Learner ▸ Switch learner** | The backup question again (there is work since); the row says "⚠ Backup out of date …" if you choose **Not now** |
| 6.10 | Choose **Test Student**, **Forgot my PIN…**: a wrong code, then the code from 6.6 (any case, with or without dashes) and a new PIN | The wrong code is refused with what to check; the right one opens Test Student's path. The new PIN works next time; 1111 does not |
| 6.11 | Signed in as yourself, **Learner ▸ Change my PIN…** | Needs the PIN you use now; the new one works from then on |
| 6.12 | Start screen: **Add learner from file…** and choose your backup from 6.8 | "Combine your two copies?" with when each was saved; your PIN; your path opens with everything from both copies (nothing doubled), and the status line says they were combined. Then **Back up** onto that same file: the status says the copy already there was combined in first |
| 6.13 | If you can: another computer, or a second Windows account on this one. **Add learner from file…** with your backup | "Add {you}?", saying which computer saved it and when; your PIN opens it there. (A second Windows account shares the same learners' folder, so you may find yourself listed already) |
| 6.14 | **Settings…** on the start screen: lock after **5 minutes**. Sign in, open an item, and leave PLC+ alone for 5 minutes | The start screen: "PLC+ locked itself after 5 minutes without use …", you chosen. Your PIN brings you back to the same item and tab |
| 6.15 | Finish a module check (3.5 or 5.6) | After "That completes module …", "Module N is complete: back up your progress?" |
| 6.16 | Close PLC+ with work since your last backup; press **Cancel** | PLC+ stays open. Close again and press **Not now**: it closes |
| 6.17 | Start screen: choose **Test Student**, **Remove from this computer…** | Needs Test Student's PIN; then "Back up … first?" with **Back up, then remove…**, **Remove without a backup** and **Cancel**. Remove: Test Student is gone from the list and the file is in the Recycle Bin |
| 6.18 | **Open the learners' folder**; then **Settings…**, choose another folder, **Save** | File Explorer opens on the folder. Settings warns how many learners stay in the old folder; after saving, the empty list says where PLC+ is looking and how to go back (**Use the usual folder**) |

---

## Hand-test 2 — the preview for review (plan 2.1–2.11), 2026-11-04

This replaces hand-test 0: the one-machine window grew into the preview the instructors will review. It has six machines,
each with a challenge and two programs. Do this before sending the preview out; `docs/INSTRUCTOR-REVIEW.md` is what the
instructors read.

| # | Do this | You should see |
|---|---|---|
| 2.1 | Open `manual-test\PLCPlus.exe` | "PLC+ — preview for review": Challenge "Light the pilot lights", Program "Works", the task in one sentence, three rungs on the left, two buttons, a Mode switch and three lights on the right, the help panel (F1 hides and shows it) |
| 2.2 | Hold **Button 1**; then hold both; turn **Mode** to Auto | Green on with Button 1; Amber only with both; Red goes off in Auto. Each light says ON or off beside it, and the rungs turn green and TRUE as power passes |
| 2.3 | Open **What every part is doing** and **The wiring** | Every part's state in words; every tag with what it means (PB1 input, normally open, …) |
| 2.4 | Choose **Run a traffic light**, turn **Run** on, watch for 15 s | Green 5 s, yellow 2 s, red 5 s, then green again; never two at once. The TON boxes show ET counting up and Q |
| 2.5 | **Pause**, then **Step one scan** across the change from red to green | Red goes off and green comes on in the same scan; T1, T2 and T3 reset one scan after T3 finishes |
| 2.6 | Choose **Open and close a garage door safely**. Tick **keep pressed** under Open, untick it; when the door is open, do the same with Close, and while it comes down choose **Step into the doorway** | The door rises to the top and stops (Top limit ON); it comes down; with someone in the doorway it stops and does not come down on them. The door's words say where it is and which way it is going |
| 2.7 | Program **A common mistake**, then **Check this program** | 4 of 5 points. "Something in the doorway" failed: "the door must stop coming down. At 6.1 s it was on." A hint for that test (put EyeClear on the down rung), and what happened, moment by moment, ending in ✗ |
| 2.8 | Choose **Fill and drain a tank**, turn **Mode** to Auto, watch 20 s | Fill valve OPEN until the high float, then the drain valve until below the low float, then filling again. The level shows inside the tank; the floats say liquid or dry |
| 2.9 | Choose **Sort metal from plastic**; Tab to the Start button and hold the **Space bar** a moment | The belt runs (it keeps running: seal-in). M (metal) parts are pushed into Bin A at the photo-eye; P (plastic) parts ride on to Bin B. The counts show under each bin |
| 2.10 | For each of the six challenges: **Works** → Check, then **A common mistake** → Check | Works passes every test; the mistake fails at least one test you can see, with a message and a hint that make sense to a student |
| 2.11 | **Reset** after checking | The machine and clock start again; the test results stay |
| 2.11a | Keyboard only: from the Challenge list, press Tab | The order is Program, the machine's Pause/Reset, the machine's buttons and switches, then the two lists under it, then Check this program; the help panel comes last |
| 2.12 | Anything about the look, the words, the order of the challenges | Notes go back into the plan before the preview goes to the instructors |

## Hand-test 5 — assessment (plan 5.2–5.6), 2026-11-04

| # | Do this | You should see |
|---|---|---|
| 5.1 | **3.5 Module check**, tab **Exercise** | What it covers, then six questions: a choice, a match (a list beside each symbol), the seal-in truth table (TRUE/FALSE per row), a choice, a "choose every one", and a number in mA |
| 5.2 | Press **Check my answers** with nothing answered | Every question "✗ Not answered yet." and "Not passed yet: 0 of 6 right". The tree shows 3.5 with "best 0 of 6" |
| 5.3 | Answer all six, one of them wrong; check | The wrong one says "Not quite. Look again…" and does **not** give the answer; the right ones say why. Fix it and check: "Passed" |
| 5.4 | Mark 3.1–3.4 read (if not yet) | When the four are read and the questions passed: module 3 ✓ in the tree, "That completes module 3" |
| 5.5 | Open **module 3's first page** | "What you will be able to do": each outcome marked ✓ mastered (or ↺ review suggested, with the reason, if a question on it was answered wrong last time) |
| 5.6 | **5.6 Module check**, Exercise; scroll to question 3 | A motor station with a fault. Press Start: nothing happens, and the Stop contact shows FALSE though nobody presses Stop. Choose "The wire to Stop is broken". Question 4: the garage door will not open |
| 5.7 | **5.2**, Example, Program **A common mistake**, **Check this program**, then **Replay the failed test** | The clock line says "REPLAYING the test …"; the test presses Start itself; the motor runs only while Start is held; it stops at about 1.5 s and pauses, and the status line gives the reason. **Reset** goes back to working it yourself |
| 5.8 | **6.1** (traffic light), Example, **Check this program** | 3 of 3. The first test now also checks yellow at 5 s and red at 7 s, each within 0.05 s, and yellow before red |
| 5.9 | **2.3 AND, OR and NOT**, Exercise: get a row wrong and check | Practice questions show the right answer when yours is wrong |

---

## Hand-test 4 — modules and items (plan 4.1–4.12), 2026-11-04

The window has changed: the learning path is on the left, and the machines are now items in modules 5 and 6. Hand-tests 2 and 3
still apply, inside an item's **Example** and **Exercise** tabs (5.1 pilot lights, 5.2 motor, 5.3 garage door, 5.4 tank, 5.5
sorter, 6.1 traffic light). This test starts from no progress: if you have run this build before, delete
`%LocalAppData%\PLCPlus\progress\preview.json` first.

| # | Do this | You should see |
|---|---|---|
| 4.1 | Open `manual-test\PLCPlus.exe` | The learning path on the left: 12 modules, 1–6 with items, 7–12 "Coming later"; "0 of 32 items complete". Module 3's page on the right (the first written module): Recommended first, What you will be able to do, Topics, the items, and **Start with 3.1 …**. The status line says modules 3 and 5 are written |
| 4.2 | Choose **1.1**, then **6. Timers and counters** | 1.1: "This page is still to be written", and **I have read this** is greyed (its tooltip says why). Module 6's page says module 5 is recommended first (orange), that you can still start, and that PLC+ notes it |
| 4.3 | Choose **5. Basic ladder programming**, then **Start with 5.1 …** | 5.1 opens on its **Learn** tab; the header says about 40 minutes |
| 4.4 | Open **Example** (Ctrl+2) | The pilot station runs the working program; Program has *Works* and *A common mistake*; Check this program passes. The tree does not change (examples do not count) |
| 4.5 | Open **Exercise** (Ctrl+3). **Click** the contact and type **PB1**, Enter (the Tag box takes the typing; nothing is added to the rung). Build the three rungs and press **Check my program** (top right or under the machine) | When it passes: the status line says 5.1 is complete, "Module 5: 1 of 6 complete", and "Next: 5.2 … (Next ▸, top right)"; the tree shows ✓ 5.1. **Start again ▾** offers only an empty program and the mistake, not the working program |
| 4.6 | Open **Reference** (Ctrl+4) | Contacts, coils, and AND/OR as truth tables. Symbols such as -\| \|- appear whole in the tables |
| 4.7 | Choose **3.3 The seal-in circuit** | A drawn ladder diagram (not running) and a truth table in the lesson; **I have read this** at the bottom. Press it: ✓ in the tree, and module 3's count goes up |
| 4.8 | Choose **3.5 Module check**, tab **Exercise** | The four items it covers and where you are with each |
| 4.9 | **Next ▸** and **◂ Previous**; Go ▸ **Continue where I left off** | They move through the path in order; Continue opens the first item not complete |
| 4.10 | On 5.2, **File ▸ Save My program as…** (from any tab) and **Save the program as a picture…** | The file is named "5.2 The seal-in… — My program"; the picture is saved. On a reading such as 3.1 these File items are greyed, and their tooltips say where they work |
| 4.11 | Close PLC+ and open it again | It opens on the item you were on (or the one after it, if you finished it); the marks and counts are as you left them |
| 4.13 | F1 on each tab | The help panel's first part says what this screen is for (module, Learn, Example, Exercise, Reference) |
| 4.12 | A short window (or a laptop screen): 5.2's Exercise tab | The tab scrolls so the rungs keep their room; Problems and Check my program are below |

---

## Hand-test 3 — the ladder editor (plan 3.1–3.6), 2026-11-04

| # | Do this | You should see |
|---|---|---|
| 3.1 | Challenge **Start and stop a motor**, Program **My program (edit it)** | The tools appear above the rungs; one rung with an empty contact and coil, both marked with a red "!"; Problems lists them; the PLC says it is stopped until the problems are fixed; the help panel hides (F1 shows it) |
| 3.2 | The contact is selected: type **Start** in Tag and press Enter | The contact shows Start; the status says it uses Start |
| 3.3 | Press **Branch**; type **Motor** in the new contact's Tag, Enter | A branch around Start with Motor below it (the seal-in) |
| 3.4 | Click the coil, type **Motor**, Enter; with the coil selected press **-\| \|- Contact** and type **Stop** | The contact goes before the coil; no problems left; the PLC runs: hold Start and the motor runs and stays on, Stop stops it |
| 3.5 | **New rung**: type **Motor** for its contact and **RunLight** for its coil (Tab into the rungs and use → to reach the coil) | The Running light follows the motor |
| 3.6 | **Check this program** | 3 of 3 points |
| 3.7 | Keyboard only: Tab to the rungs; ← → move along a rung, ↑ ↓ between rungs; **O** adds a contact, **Q** a coil, **Delete** deletes, **Ctrl+Z** undoes, **Enter** goes to the tag box | Each does what it says; the status line says what happened |
| 3.8 | Select the **Start** contact and change its tag to **Strat** (a typo) | The status: "'Strat' is a new tag (declared as BOOL). Did you mean Start? If so, Undo (Ctrl+Z) and type Start." Problems warns: "Nothing ever turns 'Strat' on … Check the spelling against the machine's wiring." Undo puts Start back |
| 3.9 | **Box ▾ ▸ Timers ▸ TON** | A TON box with T1 and PT T#1s; its PT box in the properties panel; type T#2s, Enter |
| 3.10 | Drag **-( )- Coil** from the tools onto a contact | A coil is added after it |
| 3.11 | Right-click the **Start** contact ▸ **Force Start ON** | "FORCED TRUE" in orange under Start; the motor runs without the button; Remove the force |
| 3.12 | **Start again ▾ ▸ A copy of "A common mistake"**, then fix it | The mistake's program is now yours to fix; Check passes once it is fixed |
| 3.13 | **File ▸ Save the program as a picture…** | A PNG of the rungs with a title |
| 3.14 | Close PLC+ and open it again; choose My program | Your program is as you left it |

---

## Hand-test 1 — the engine's reference programs (plan 1.11, 1.12), 2026-11-04

Nothing to run: this is reading. (The Allen-Bradley comparison waits for the lab instructor.)

| # | Do this | You should see |
|---|---|---|
| 1.1 | Open `tests\golden\R02.trace.txt` and `R02.json` | The trace lists the moments something changed: the switch on at 0.1 s and off at 0.4 s (too short; the lamp stays off), on again at 0.6 s, the lamp on at 1.1 s (0.5 s later). Say whether this way of showing a program's behaviour is clear |
| 1.2 | Open `R11.trace.txt` | The flasher: green 1 s, yellow 0.51 s (one scan more than 0.5 s, because the timers reset each other a scan apart) |
| 1.3 | Read `docs\LAB-COMPARISON.md` | Each program written for Studio 5000, the table of differences, and how to run the comparison. Say who will run it on the Allen-Bradley PLC, and whether anything in the method does not suit the lab |
