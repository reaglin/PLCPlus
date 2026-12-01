# PLC accuracy review — modules 9, 10 and 12, 2026-12-01

A review agent acting as a Florida college PLC instructor (Allen-Bradley ControlLogix/CompactLogix lab, Studio 5000; IEC 61131-3,
Siemens, process control and machine safety) read the three modules' pages, Reference pages, glossary entries, labs, questions, the
machines' source (`tools/make-advanced-modules.py`), the simulated instructions and parts, the Structured Text engine and the outcome
mapping. It confirmed the numbers that were right (scaling arithmetic and quiz answers; the P-only offsets; NE 43's 3.6/3.8/20.5 mA;
the 1769-IF4's 4000–20000; Siemens' 27648; Modbus function codes and 40001 = register 0; IEC 60204-1 stop categories; PL a–e and SIL
1–3; 120 × f ÷ poles; V/Hz; Ziegler–Nichols PI; the 500 ms watchdog; REAL to INT rounding halves to even), that every working program
passes and every common mistake fails, that each question has exactly one right answer, and that the safety item says plainly that
an ordinary PLC program is not a safety function. **3 errors, 12 misleading, 13 improvements; all fixed or answered below.**

| # | Severity | Finding | Fix |
|---|---|---|---|
| 1 | error | TONR called "IEC"; Logix ST's TONR is not retentive | Dialect tables: IEC has only TP/TON/TOF; AB retentive is RTO (ladder) / RTOR (ST), Logix ST's TONR is non-retentive; quiz pair fixed |
| 2 | error | The derivative's sign in the PID formula | − TD × dPV/dt with E = SP − PV (+ when DIRECT); the code's comment matched |
| 3 | error | Module 12 check promised a dialect question; o2 mixed safety and dialects | New outcome **plc.m12.o4** (dialects); o2 is safety only; check question q11 added |
| 4 | misleading | AB PID gain equals KP only without % scaling; "minutes" only for dependent gains | Both stated, with Kc = KP × (PV span ÷ 100) |
| 5 | misleading | Fast versus slow oscillation diagnosis swapped | Too much gain: quick swings near the natural period; integral too fast: long slow swings. The dryer's "too much gain" really oscillates at about 5.5 s (a 5-s sampled trace had made it look slow) |
| 6 | misleading | NE 43's high failure level missing | ≥ 21 mA added, with 1–5 V and 2–10 V live zeros |
| 7 | misleading | A real 1769-IF4 does not read 0 on a broken wire | Under-range 3200 and a status bit, stated beside PLC+'s 0 |
| 8 | misleading | Data format confused with resolution | 14-bit converter, about 1.3 µA a step |
| 9 | misleading | "CV, control variable" and the ISA-5.1 citation | Controller output / manipulated variable; PV is the controlled variable; ISA-51.1 cited |
| 10 | misleading | "Inputs are read only between scans" is untrue on Logix | Framed for PLC+ and image-based PLCs; Logix updates asynchronously but the task is stuck; q7 reworded |
| 11 | misleading | IEC ST taught without saying Studio 5000 differs | "On Studio 5000" sections in 10.1, 10.3, 10.4 and 10.5 (no VAR blocks, TONR with .PRE/.TimerEnable/.DN, zero-based arrays, AOIs in their own editor) |
| 12 | misleading | Positive opening and broken-wire safety run together | Two reasons stated separately (IEC 60947-5-1 Annex K) |
| 13 | misleading | Reset acted while held | Ready now sets on the **falling edge** of Reset in the 12.3 Example and Exercise, with a test that a held Reset does not make it ready |
| 14 | misleading | Outcome map overclaimed (FBD, HMI screens, network configuration, 0–10 V) | Marked *partly* in the tables and pages; the remainder listed as left to the course |
| 15 | misleading | ISA-18.2 states incomplete; "alarms need action" credited to ISA-101 | Four core states named; the rule credited to ISA-18.2 |
| 16 | improvement | o1 named 0–10 V that is never practised | o1 reworded: scale 4–20 mA, explain the other ranges |
| 17 | improvement | P-only bias | One sentence on BIAS |
| 18 | improvement | Time constant definition | 63 %, from the end of the dead time |
| 19 | improvement | `**` missing from the precedence table; `-2**2` | Added; the parser now binds `**` tighter than a minus sign (−4, as IEC 61131-3 has it; test) |
| 20 | improvement | The watchdog counts all loops in a scan | "100,000 turns of loops in all in one scan" |
| 21 | improvement | Unused Delay in 10.5's sample | Removed |
| 22 | improvement | The two-channel try-it was not latched | Latched, with a Reset on release with both channels open |
| 23 | improvement | Logix ConnectionFaulted bit | Mentioned |
| 24 | improvement | PLC-5 addresses are octal rack/group/bit | Own row, I:012/07 |
| 25 | improvement | Drive restart after reset depends on 2-wire mode | PowerFlex 525 t064 named on the page and in the lab |
| 26 | improvement | Logix Mini/Lite have no ST | Said on 10.1 and in lab 10 |
| 27 | improvement | 12.3 Example: the PLC stops the fan only to show the logic | Said on the page |
| 28 | improvement | 12.1: status 3 also fires if feedback is lost while running | Status 3 is now "Failed: no running feedback" in the brief, the HMI and the check |

Not changed: the 9.1 loop check still tests only the low failure limit (the simulated transmitter never sends ≥ 21 mA); the page now
names both limits.
