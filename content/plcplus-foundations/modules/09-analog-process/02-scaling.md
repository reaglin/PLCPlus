---
id: plc.m9.scaling
title: Scaling to engineering units
minutes: 50
objectives: [plc.m9.o1]
builds-on: plc.m9.analog-signals
example: u9.boiler-pressure
exercise: u9.tank-level
lab: [lab-9-scaling]
reference: [scaling, analog-signals]
---

# Scaling to engineering units

A raw count of 13600 means nothing to an operator. **Scaling** turns it into **engineering units**: the units of the thing measured, such as 6.0 bar, 60 % full or 85 °C. Every analog program starts with it.

## The straight line

A transmitter's signal is a straight line between two points: the bottom of the range and the top. Scaling draws that line backwards:

**value = (raw − raw at the bottom) × (top − bottom) ÷ (raw at the top − raw at the bottom) + bottom**

For a 0–16 bar transmitter on PLC+'s input (4000 to 20000 counts), at 12000 counts:

(12000 − 4000) × (16 − 0) ÷ (20000 − 4000) + 0 = 8000 × 16 ÷ 16000 = **8.0 bar**

The same formula works for ranges that do not start at 0. A cold room's −30 to +10 °C transmitter at 8000 counts: (8000 − 4000) × 40 ÷ 16000 − 30 = **−20 °C**.

## SCP: the scaling instruction

Allen-Bradley's **SCP** (Scale with Parameters) box does the formula for you. PLC+ has it in **Box ▾ ▸ Analog and PID**:

| SCP operand | Means | For a 0–16 bar transmitter |
|---|---|---|
| IN | the raw count | PressRaw |
| INMIN, INMAX | the counts at the bottom and top | 4000, 20000 |
| SCMIN, SCMAX | what the bottom and top mean | 0.0, 16.0 |
| OUT | where the answer goes | Pressure (a REAL) |

SCP does **not** stop at the ends: 3200 counts gives −0.8 bar. That is useful: a reading below the range is a sign of trouble, and the broken-wire check from 9.1 still works on the raw count.

[[see-example: 1]]

## REAL, not INT

Put the answer in a **REAL** tag, so 8.5 bar stays 8.5. If you scale with MUL and DIV instead of SCP, remember module 7: with whole numbers, **multiply before you divide**, or better, do it in REAL. Dividing 8000 by 16000 in whole numbers gives 0, and everything after it is 0 too.

A display takes a whole number: MOVE a REAL into an INT and it is **rounded** to the nearest (8.5 goes to 8, 9.5 to 10: an exact half goes to the even number).

## How to do it

**First, the Example tab:** a boiler pressure display. Move the slider and watch the display follow in whole bar. Choose *A common mistake*: its SCP starts the input range at 0 counts instead of 4000, so 0 bar shows 3. The live zero matters.

**Then the Exercise tab:** a 2000-litre tank with a level transmitter. Scale LevelRaw to the level in percent in a REAL tag of your own (type a new name such as Level into SCP's OUT, then make it a REAL in the tag list), show it on Level, %, and show the volume in litres (each % is 20 litres). Open the supply or drain valve by hand to move the level. Press **Check my program**.

[[example: SCP in action]]

Type raw counts into **Raw**: 4000 gives 0 %, 12000 gives 50 %, 20000 gives 100 %. The second SCP turns the same count into 0–16 bar. Try 3200 and 21000: SCP carries the line on past the ends.

[[try-ladder: programs/learn/m9-scale-try.json]]
