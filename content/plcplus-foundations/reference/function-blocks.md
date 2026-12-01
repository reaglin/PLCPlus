---
title: Function blocks and program organization
---

# Function blocks and program organization

```
FUNCTION_BLOCK Name
VAR_INPUT  … END_VAR      // given by the caller
VAR_OUTPUT … END_VAR      // given back
VAR        … END_VAR      // its own memory, timers too
    … statements, using only its own variables …
END_FUNCTION_BLOCK

VAR  P1, P2 : Name;  END_VAR
P1(In1 := …, Out1 => …);
```

| IEC 61131-3 | Allen-Bradley | Siemens |
|---|---|---|
| program | program (in a task), routines | organization block (OB1) |
| function block, instance | Add-On Instruction, its tag | FB with an instance DB |
| function | (a routine, JSR) | FC |
| task (cyclic) | continuous, periodic, event tasks | cyclic OB1, cyclic interrupt OBs |

*Sources: IEC 61131-3:2013; Rockwell Automation 1756-PM005 (tasks, programs, routines) and 1756-PM010 (Add-On Instructions); Siemens TIA Portal / S7-1200 System Manual.*
