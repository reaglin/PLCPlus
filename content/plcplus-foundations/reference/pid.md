---
title: The PID instruction
---

# The PID instruction

**CV = KP × ( E + (1 ÷ TI) × ∫E dt − TD × dPV/dt )** with E = SP − PV, held between CVMIN and CVMAX (the dependent, ISA form; the derivative acts on the PV, so its sign is the opposite of the PV's change; with DIRECT, E = PV − SP and the D term is + TD × dPV/dt).

| Term | Reacts to | Too much | Too little |
|---|---|---|---|
| **P** (KP) | the error now | oscillation | sluggish; an offset with P only |
| **I** (TI) | the error over time; removes the offset | overshoot, slow swings (TI too short) | slow to remove the offset (TI too long) |
| **D** (TD) | how fast the PV changes | a jittery output (amplifies noise) | (most loops use none) |

| PLC+ operand | Allen-Bradley PID |
|---|---|
| KP | Kc (dependent gains); Kc = KP × (PV span ÷ 100) when the PID works in % of span (MAXS/MINS set; always in PIDE) |
| TI as a TIME, such as T#30s | Ti in **minutes per repeat** (0.5), with dependent gains |
| TD as a TIME | Td in **minutes**, with dependent gains |
| DIRECT off: E = SP − PV | reverse acting (E = SP − PV) |
| DIRECT on: E = PV − SP | direct acting (E = PV − SP) |
| MAN, MANCV | software manual and its output |
| CVMIN, CVMAX | output limits (%) |

- **Anti-windup:** while CV is at a limit the integral does not grow further.
- **Bumpless:** back from manual, the integral starts from the manual output.
- Run the loop at a steady rate (a periodic task on Allen-Bradley); PLC+ runs it every 10 ms scan.

*Source: Rockwell Automation 1756-RM006, Logix 5000 Controllers Process Control and Drives Instructions (PID, PIDE): dependent and independent gains, scaling to % of span, BIAS.*
