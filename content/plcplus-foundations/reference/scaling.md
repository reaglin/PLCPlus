---
title: Scaling (SCP)
---

# Scaling (SCP)

**value = (raw − raw min) × (eng max − eng min) ÷ (raw max − raw min) + eng min**

| SCP operand | Means |
|---|---|
| IN | the raw count |
| INMIN, INMAX | the raw counts at the bottom and top of the range (4000, 20000 in PLC+) |
| SCMIN, SCMAX | the engineering values there (0.0 and 100.0 %, or −30.0 and 10.0 °C) |
| OUT | a **REAL** tag for the answer |

- SCP does not clamp: a count below INMIN gives a value below SCMIN.
- With MUL and DIV in whole numbers: **multiply first**, or 8000 ÷ 16000 = 0.
- MOVE a REAL into an INT display and it is rounded to the nearest (an exact half to the even number).
- Siemens: NORM_X (raw to 0.0–1.0) then SCALE_X (0.0–1.0 to engineering units).

*Sources: Rockwell Automation 1756-RM003, Logix 5000 Controllers General Instructions (SCP, Scale with Parameters); Siemens S7-1200 System Manual (NORM_X, SCALE_X).*
