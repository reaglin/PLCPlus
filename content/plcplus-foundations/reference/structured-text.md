---
title: Structured Text
---

# Structured Text

| Write | Means |
|---|---|
| `A := B;` | A becomes B (`=` compares) |
| `(* … *)`, `// …` | comments |
| `NOT`, `AND` (`&`), `XOR`, `OR` | logic, in that order of strength |
| `*  /  MOD` then `+  -` | arithmetic (whole numbers drop the remainder) |
| `<  >  <=  >=  =  <>` | compare |
| `**` | to the power of (binds tighter than a minus sign) |
| `VAR  x : INT := 0;  END_VAR` | a tag of the program's own (IEC; Studio 5000 keeps all tags in its tag database instead) |
| `T#2s`, `16#FF`, `2#1010`, `3.5` | a time, hex, binary, a REAL |

Functions: ABS, SQRT, EXPT, MIN, MAX, LIMIT(min, in, max), SEL(g, in0, in1), TRUNC, and conversions such as INT_TO_REAL, REAL_TO_INT (to the nearest; halves to even), TIME_TO_DINT (milliseconds).

| Rung | ST |
|---|---|
| contacts in series | `A AND B` |
| a branch | `A OR B` |
| normally closed | `NOT A` |
| coil | `X := …;` |
| seal-in | `Motor := (Start OR Motor) AND Stop;` |

*Sources: IEC 61131-3:2013, Programmable controllers, Part 3: Programming languages; Rockwell Automation 1756-PM007, Logix 5000 Controllers Structured Text Programming Manual.*
