---
title: Loops
---

# Loops

```
FOR i := 1 TO 10 BY 1 DO … END_FOR;
WHILE cond DO … END_WHILE;
REPEAT … UNTIL cond END_REPEAT;
EXIT;      // leave the loop
```

- The whole loop runs **inside one scan**: inputs are not read meanwhile. Never wait for an input in a loop.
- Keep loops short: the **watchdog** stops a scan that takes too long (PLC+: more than 100,000 turns in one scan; Allen-Bradley: the task's watchdog time).
- Keep the index inside the array's declared range, or the PLC stops with an index fault.

*Sources: IEC 61131-3:2013; Rockwell Automation 1756-PM007 and 1756-PM005 (tasks and the watchdog).*
