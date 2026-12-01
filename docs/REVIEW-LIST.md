# PLC+ — waiting for Ron

One list of everything that waits for Ron, kept current with every ⚠️ in `docs/DEVELOPMENT-PLAN.md` (the plan has the detail).
Close an item with Ron's words and the date; it then moves to **Closed** at the end.

## Open

| # | What | Where | Since |
|---|---|---|---|
| 1 | **Hand-test 19 — the readiness round**: the five free Tools, Hide menu, Ask the AI's own tab, Send feedback about this page, Fold the modules, the Print tab, the courses each module's outcomes meet, the window at 1280 × 720 | `docs/MANUAL-TESTING.md` (top); `manual-test\PLCPlus.exe`; plan RR.7, W.8–W.14, 13.17 | 2026-12-01 |
| 2 | **The outcome mapping** to Florida's PLC course guides (ETS1542C, ETS2542C, ETS1542, ETS2544C, and **ETS1540**, added 2026-12-01 when its guide was published): is each book outcome placed against the right guide outcome? The rows marked *partly*, and the gaps left to the course | `docs/OUTCOMES.md` (written by `tools/make_outcomes.py`); plan W.13, RR.14 | 2026-12-01 |
| 3 | **The 2.0.0.0 Store package** (Ron, 2026-12-01: the 1.2.0 became 2.0.0 for the core changes; free, no add-ons): **WACK** (`.\packaging\run-wack.ps1`, administrator) on `artifacts\store\PLCPlus_2.0.0.0_x64_bundle.msixupload` (69.6 MB), then **upload** it in Partner Center (PLC+ → Update → Packages); Claude then enters the listing, the ten screenshots and the testers' notes and submits. Hand-test 20 on `manual-test\PLCPlus.exe` (now 2.0.0) first | plan 2.0.1–2.0.4; `docs/release/STORE-SUBMISSION.md` | 2026-12-01 |
| 4 | **softwareplus.ai/plcplus**: read the page, help and testers' guide as updated for the readiness round (live) | plan RR.8 | 2026-12-01 |
| 5 | **Hand-test 20 — modules 9, 10 and 12** (written 2026-12-01): the Structured Text editor (and that Ctrl+Z undoes Start again ▾), the PID and trends, tuning, the safety item's reset on release and the two-channel guard, the drive; the two reviews' fixes | `docs/MANUAL-TESTING.md` (top); `manual-test\PLCPlus.exe`; plan RR.9–RR.14; `docs/ux-reviews/2026-12-01-modules-9-10-12.md`, `docs/PLC-REVIEW-MODULES-9-10-12.md` | 2026-12-01 |
| 6 | Hand-tests 13–18 (notes, Ask the AI, the Laboratory tab, Review and the Reader, Pop out, the Read link and examples, the window's room) | `docs/MANUAL-TESTING.md`; plan 13.3–13.16, W.1–W.7 | 2026-11-15 to 2026-11-23 |
| 7 | Help ▸ Check for a new version in the Store-installed copy | plan 12.6, 12.12 | 2026-11-24 |
| 8 | The real lab exercises for the Laboratory tab (Ron and the instructors supply them) | plan 13.5 | 2026-11-15 |
| 9 | The lab comparison on the Allen-Bradley PLC (who runs it) | plan 1.12; `docs/LAB-COMPARISON.md` | 2026-11-04 |
| 10 | The instructors' review of the flow and the content | plan 2.11, 4.9, 9.8; the review site | 2026-11-04 |
| 11 | Hand-tests 0–11 and the usability round (verdicts) | plan 11.3 | 2026-11-05 |

## Closed

| # | What | Ron's answer |
|---|---|---|
| C1 | Question 15: an instructor removing a student who has left — is opening the learners' folder enough? | *Ron, 2026-12-01: accepted* (D4, the recommendation (a)); an instructor PIN only if the lab instructors ask |
| C2 | Plan 13.14's two D21 close calls: 3.3's relay seal-in, 6.3's TON beside a TONR | *Ron, 2026-12-01: accepted* (D4); testers may still raise them |
| C3 | Question 16: which tools go under Tools | *Ron, 2026-12-01 (D8): all of them* — the ladder editor, the number converter, the truth table and logic rung, Ohm's law, Check a report; built (13.17) |
| C4 | The outcomes: which course guides | *Ron, 2026-12-01 (D9): find Florida's PLC course guides, request any missing, map to those with the most offerings*; built (W.13); ETS1540's guide requested, published the same day and mapped (RR.14) |
| C5 | Question 17: Who is learning? opening by itself | *Ron, 2026-11-23: "Yes."* |
