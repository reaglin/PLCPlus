# PLC+ — waiting for Ron

One list of everything that waits for Ron, kept current with every ⚠️ in `docs/DEVELOPMENT-PLAN.md` (the plan has the detail).
Close an item with Ron's words and the date; it then moves to **Closed** at the end.

## Open

| # | What | Where | Since |
|---|---|---|---|
| 1 | **The 3.0.0.0 Store package & Hand-test 24** (Learning Core 3.1.2; free, no add-ons): run **Hand-test 24** on `manual-test\PLCPlus.exe`, run **WACK** (`.\packaging\run-wack.ps1`, administrator) on `artifacts\store\PLCPlus_3.0.0.0_x64_bundle.msixupload` (**80.9 MB**, `DeanEaglin.PLC_xs303fgqvwdg8`), and upload/submit in Partner Center (listing §11, ten redrawn screenshots §8, testers' notes §10) | `docs/MANUAL-TESTING.md` (Hand-test 24); `docs/release/STORE-SUBMISSION.md`; plan 3.0.1–3.0.3 | 2026-12-10 |
| 2 | **softwareplus.ai/plcplus (3.0.0)**: review the updated program page, help, and privacy policy (effective 2026-12-10) | `SoftwarePlus\site\plcplus\`; plan 3.0.2 | 2026-12-10 |
| 3 | **The outcome mapping** to Florida's PLC course guides (ETS1542C, ETS2542C, ETS1542, ETS2544C, and **ETS1540**, added 2026-12-01 when its guide was published): is each book outcome placed against the right guide outcome? The rows marked *partly*, and the gaps left to the course | `docs/OUTCOMES.md` (written by `tools/make_outcomes.py`); plan W.13, RR.14 | 2026-12-01 |
| 4 | Hand-tests 13–23 (prior feature walkthroughs; superseded for release smoke-testing by Hand-test 24) | `docs/MANUAL-TESTING.md` | 2026-11-15 to 2026-12-07 |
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
