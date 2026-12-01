# UX review — the readiness round, 2026-12-01

Cognitive walkthrough and Nielsen heuristic evaluation, from source, by the `ux-reviewer` agent, of what changed in the readiness round
(plan RR, 13.17, W.8–W.14): the five free Tools, Hide menu, Ask the AI's own tab, Send feedback about this page, Fold the modules, the
Print tab, the outcome table, help texts, status lines, tooltips and access keys. Checked against `..\..\USABILITY-CHECKLIST.md`.

**1 critical, 4 major, 11 minor.** Fixed as below; what was not changed says why.

## Critical

| # | Finding | Fix |
|---|---|---|
| C1 | Free ladder editor: unsaved programs lost without a warning — Save as… cleared the "changed" flag even when cancelled or failed, and one flag stood for every machine | ✅ fixed: `SaveProgram()` returns whether it wrote the file; unsaved programs are tracked per machine; closing names them in the family's `ChoiceWindow` (**Close without saving** / **Go back and save**); Switch learner waits for the answer |

## Major

| # | Finding | Fix |
|---|---|---|
| M1 | Number converter: a typed number in BCD mode went straight into the bits (1234 → not BCD); the box did not say decimal | ✅ fixed (here and on the Learn pages' try-number): in BCD the typed decimal 0–9999 becomes its digits, four bits each; the box says "decimal" and its range; the messages say to type in decimal |
| M2 | Truth table tool: an error left the old table and rung on screen, the message only at the foot | ✅ fixed: the table and rung are replaced by the message in red, live for screen readers |
| M3 | Go menu access-key clashes (Tools/My notes tab, Print tab/Previous item, Show or hide/LMS) | ✅ fixed: My notes ta_b, Pr_int tab, Show or hi_de the menu (PlusBook Learning) |
| M4 | Item page access-key clashes: Send _feedback with _File, _Ask the AI with the _AI menu, the free editor's Save _as with P_ause and _Open with Pop _out | ✅ fixed: Send feedback… and Ask the AI (Enter asks) have no access key; the free editor's buttons are Ope_n, Sa_ve, Save as a _picture. **Not changed:** the _Print tab and the Example tab's _Program label (only on the Example tab), and the clashes that were already there (Lab_oratory/Pop _out, My no_tes/_The wiring, Revie_w/_What every part is doing, P_ause/_AI, Replay the _failed test/_File): a test of unique access keys per screen is left for the next round (plan RR.7) |

## Minor

| # | Finding | Fix |
|---|---|---|
| m1 | Start screen: tool buttons clashed with Open, New learner, the folder, Testing guide | ✅ Ladder _editor, Number conve_rter, Truth table and r_ung, O_hm's law and circuits, Chec_k a report |
| m2 | F2 on the rungs went to the Tag box, not the menu | ✅ F2 is the window's again; Enter still opens the Tag box |
| m3 | Modules 9, 10, 12: the outcome table did not say the module is not written | ✅ a line before the table: in development, the outcomes it will meet |
| m4 | "optional N" unexplained; ETS1542 two columns from ETS1542C | ✅ "optional outcome N"; courses in the order ETS1542C, ETS1542, ETS2542C, ETS2544C |
| m5 | Print not reachable from a module's first page | ✅ the module page's help says how (open an item, Print, Ctrl+9) |
| m6 | Page feedback only on an item's My notes tab | Not changed: the W.10 rule puts it there; Help ▸ Send feedback covers the rest |
| m7 | The feedback status says the form opened even when the browser failed; "your name and email are up to you" | Wording fixed ("leaving your email is optional"); the status on failure not changed (the message box says what to do) |
| m8 | Tool windows had no local help | ✅ "Help on the web (F1)" under each tool's lead, F1 too |
| m9 | The free editor used the Exercise's "My program" wording | ✅ Start again's tooltip, the note above the rungs and the save message say "your program" in free mode |
| m10 | Nothing said why the path or help disappeared in a narrow window | ✅ the status line says what folded and how to bring it back |
| m11 | The path key lacked ⚒ Tools; the Go menu's Ask the AI tab had no tooltip | ✅ both added. The key's "(Modules 9, 10 and 12)" stays written in until those modules are |

Consistency: one name per tool (the truth table and rung; Ohm's law and circuits) on the Tools page, the start screen and the window
titles; tool windows titled "PLC+ — …" as the dialogs are. "Course Tools" on the start screen is the family's W.5 name and stays.

## For Ron to look at (rendered visuals)

The nine item tabs at 1280 × 720 (do they wrap?); the lavender Hide menu bar and the rotated "Menu (F2)" strip at 150–200 %; the outcome
table's columns at 1280 and 150 % text; the free ladder editor at 1280 × 720 (it scrolls); the 16 bits of the number converter at its
smallest width; Check a report opened as a tool (where it opens); the Print band at narrow widths. Hand-test 19 covers these.
