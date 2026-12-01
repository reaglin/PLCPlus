---
title: Timers, counters and blocks in Structured Text
---

# Timers, counters and blocks in Structured Text

```
T1(IN := Start, PT := T#5s);       // a TON: IN is what the rung's power was
Lamp := T1.Q;                      // read its members after the call
C1(CU := Eye, R := Reset, PV := 6);
Full := C1.Q;  Count := C1.CV;
T1(IN := Start, PT := T#5s, Q => Lamp);   // => sends an output straight to a tag
```

- **Call every timer and counter on every scan**, never inside an IF that can go FALSE.
- A rising edge of your own: `IF X AND NOT LastX THEN … END_IF;  LastX := X;` (IEC: R_TRIG).
- Your own block: `P1(Start := S1, Stop := Stop1, Run => Pump1);` gives its inputs with `:=` and takes its outputs with `=>`.

*Sources: IEC 61131-3:2013; Rockwell Automation 1756-PM007.*
